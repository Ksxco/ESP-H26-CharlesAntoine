import { createSlice } from "@reduxjs/toolkit";
import { type AuthentificationState } from "~/../../src/Components/interface";

const initialState: AuthentificationState = {
    authentifier: localStorage.getItem('Authentifier')?.toString() === 'true' ? true : false,
    username: localStorage.getItem('Username')?.toString() || '',
};

const authentificationSlice = createSlice({
    name: 'authentification',
    initialState,
    reducers: {
      login: (state) => {
        state.authentifier = true;
        localStorage.setItem('Authentifier', state.authentifier.toString());
        localStorage.setItem('Username', state.username);
      },
      logout: (state) => {
        state.authentifier = false;
        localStorage.removeItem('Authentifier');
        localStorage.removeItem('Username');
      },
      setUsername: (state, action) => {
        state.username = action.payload;
        localStorage.setItem('Username', state.username);
      },
    },
});

export const { login, logout, setUsername } = authentificationSlice.actions;
export default authentificationSlice.reducer;