import { useState } from "react";
import { useStateMutation, useStateQuery } from "./queries";
import Button from "../../shared/component/button";

export default function States() {
  const { data = [], isLoading } = useStateQuery();
  const { mutate, isPending } = useStateMutation();

  const [states, setStates] = useState<Master.State[]>([]);

  const displayStates = states.length > 0
    ? states
    : data.map((s) => ({ ...s, isDelete: false }));

  const handleChange = (index: number, field: keyof Master.State, value: string) => {
    const updated = [...displayStates];
    updated[index] = { ...updated[index], [field]: value };
    setStates(updated);
  };

  const addRow = () => {
    setStates([...displayStates, { id: 0, name: "", code: "", isDelete: false }]);
  };

  const deleteRow = (index: number) => {
    const updated = [...displayStates];
    if (updated[index].id === 0) {
      updated.splice(index, 1);
    } else {
      updated[index] = { ...updated[index], isDelete: true };
    }
    setStates(updated);
  };

  const onSubmit = () => {
    const stateForm: Master.StateForm[] = displayStates.map((s) => ({
      id: s.id,
      name: s.name,
      code: s.code,
      isDelete: s.isDelete ?? false,
    }));

    mutate(stateForm);
  };

  if (isLoading) return <div className="p-8 text-center text-blue-500">Loading...</div>;

  return (
    <div className="p-8 max-w-5xl mx-auto w-full">
      <div className="flex justify-between items-center mb-6">
        <div>
          <h2 className="text-2xl font-bold">State List</h2>
          <p className="text-gray-500 text-sm">Manage your state records</p>
        </div>
        <Button caption="+ Add State" type="button" onClick={addRow} />
      </div>

      <div className="bg-white rounded-lg shadow border overflow-hidden">
        <table className="w-full text-left border-collapse">
          <thead className="bg-gray-50 border-b">
            <tr>
              <th className="p-4 font-semibold text-gray-600">Name</th>
              <th className="p-4 font-semibold text-gray-600">Code</th>
              <th className="p-4 font-semibold text-gray-600 text-center w-32">Action</th>
            </tr>
          </thead>
          <tbody className="divide-y divide-gray-100">
            {displayStates.map((state, index) => {
              if (state.isDelete) return null;
              
              return (
                <tr key={index} className="hover:bg-gray-50 transition-colors">
                  <td className="p-4">
                    <input
                      className="w-full border rounded px-3 py-2 outline-none focus:border-blue-500 focus:ring-1 focus:ring-blue-500"
                      value={state.name}
                      onChange={(e) => handleChange(index, "name", e.target.value)}
                      
                    />
                  </td>
                  <td className="p-4">
                    <input
                      className="w-full border rounded px-3 py-2 outline-none focus:border-blue-500 focus:ring-1 focus:ring-blue-500"
                      value={state.code}
                      onChange={(e) => handleChange(index, "code", e.target.value)}
                      
                    />
                  </td>
                  <td className="p-4 text-center">
                    <button
                      className="text-red-500 hover:text-white hover:bg-red-500 px-3 py-1.5 rounded transition-colors"
                      onClick={() => deleteRow(index)}
                    >
                      Delete
                    </button>
                  </td>
                </tr>
              );
            })}
          </tbody>
        </table>
        
        {displayStates.filter(s => !s.isDelete).length === 0 && (
          <div className="p-8 text-center text-gray-500">
            No states available. Click "+ Add State" to create one.
          </div>
        )}
      </div>

      <div className="mt-6 flex justify-end">
        <Button caption={isPending ? "Saving..." : "Save Changes"} onClick={onSubmit} />
      </div>
    </div>
  );
}
