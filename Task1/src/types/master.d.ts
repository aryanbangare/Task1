declare namespace Master {
  interface StateForm {
    name: string;
    code: string;
      isDelete?: boolean;
  }
  interface State extends StateForm{
    id?: number;
  }
}