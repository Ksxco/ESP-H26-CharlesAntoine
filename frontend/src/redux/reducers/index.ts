import { createSlice } from "@reduxjs/toolkit";
import { type AuthentificationState } from "../../Components/interface";

const initialState: AuthentificationState = {
    authentifier: localStorage.getItem('Authentifier')?.toString() === 'true' ? true : false,
    username: localStorage.getItem('Username')?.toString() || '',
    isAdmin: localStorage.getItem('IsAdmin')?.toString() === 'true' ? true : false
};

const authentificationSlice = createSlice({
    name: 'authentification',
    initialState,
    reducers: {
      login: (state) => {
        state.authentifier = true;
        localStorage.setItem('Authentifier', state.authentifier.toString());
        localStorage.setItem('Username', state.username);
        localStorage.setItem('IsAdmin', state.isAdmin.toString());
      },
      logout: (state) => {
        state.authentifier = false;
        localStorage.removeItem('Authentifier');
        localStorage.removeItem('Username');
        localStorage.removeItem('IsAdmin');
      },
      setUsername: (state, action) => {
        state.username = action.payload;
        localStorage.setItem('Username', state.username);
      },
      setAdmin: (state, action) => {
        state.isAdmin = action.payload;
        localStorage.setItem('IsAdmin', state.isAdmin.toString());
      }
    },
});

export const { login, logout, setUsername, setAdmin } = authentificationSlice.actions;
export default authentificationSlice.reducer;