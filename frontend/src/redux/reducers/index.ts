import { createSlice } from "@reduxjs/toolkit";
import { type AuthentificationState } from "../../Components/interface";

const initialState: AuthentificationState = {
    authentifier: localStorage.getItem('authentifier')?.toString() === 'true' ? true : false,
    token: localStorage.getItem('token')?.toString() || '',
    username: localStorage.getItem('username')?.toString() || '',
    isAdmin: localStorage.getItem('isAdmin')?.toString() === 'true' ? true : false
};

const authentificationSlice = createSlice({
    name: 'authentification',
    initialState,
    reducers: {
      login: (state) => {
        state.authentifier = true;
        localStorage.setItem('authentifier', state.authentifier.toString());
        localStorage.setItem('token', state.token);
        localStorage.setItem('username', state.username);
        localStorage.setItem('isAdmin', state.isAdmin.toString());
      },
      logout: (state) => {
        state.authentifier = false;
        localStorage.removeItem('authentifier');
        localStorage.removeItem('token');
        localStorage.removeItem('username');
        localStorage.removeItem('isAdmin');
      },
      setToken: (state, action) => {
        state.token = action.payload;
        localStorage.setItem('token', state.token);
      },
      setUsername: (state, action) => {
        state.username = action.payload;
        localStorage.setItem('username', state.username);
      },
      setAdmin: (state, action) => {
        state.isAdmin = action.payload;
        localStorage.setItem('isAdmin', state.isAdmin.toString());
      }
    },
});

export const { login, logout, setToken, setUsername, setAdmin } = authentificationSlice.actions;
export default authentificationSlice.reducer;