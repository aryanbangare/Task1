import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { ApiService } from "../../service";


const QUERY_KEY = ["states"];

export function useStateQuery()
{
    return useQuery({
        queryKey:QUERY_KEY,
        queryFn: async() => {
            return await ApiService.get<Master.State[]>("states");
        }
    })
}

export function useStateMutation() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async (state: Master.StateForm[]) =>
      await ApiService.post<Master.State>('states/', state),
    onSuccess: result => {
      if (!result) {
        return;
      }
      const existing = queryClient.getQueryData<Master.State[]>(QUERY_KEY);
      if (!existing) {
        return;
      }
      queryClient.setQueryData(QUERY_KEY, result);
    },
  });
}