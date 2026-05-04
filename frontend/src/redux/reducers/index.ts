import { createSlice } from "@reduxjs/toolkit";
import { type AuthentificationState } from "../authentificationState";
import cookie from 'react-cookies';
import { jwtDecode } from "jwt-decode";

const initialState: AuthentificationState = {
    authentifier: cookie.load('authentifier') === 1 ? true : false,
    token: cookie.load('token') || '',
    user: null,
    isAdmin: false,
};

const authentificationSlice = createSlice({
    name: 'authentification',
    initialState,
    reducers: {
      login: (state, action) => {
        state.authentifier = true;
        state.token = action.payload;
        cookie.save('authentifier', 1, { path: '/', secure: true, sameSite: 'strict' });
        cookie.save('token', action.payload, { path: '/', secure: true, sameSite: 'strict', maxAge: 60 * 60 * 24 });
        console.log(action.payload);
        const decodedToken: any = jwtDecode(action.payload);
        state.user = decodedToken;
        state.isAdmin = decodedToken.isAdmin || false;
      },
      logout: (state) => {
        state.authentifier = false;
        state.token = '';
        state.user = null;
        state.isAdmin = false;
        cookie.remove('authentifier', { path: '/', secure: true, sameSite: 'strict' });
        cookie.remove('token', { path: '/', secure: true, sameSite: 'strict' });
      },
    },
});

export const { login, logout } = authentificationSlice.actions;
export default authentificationSlice.reducer;