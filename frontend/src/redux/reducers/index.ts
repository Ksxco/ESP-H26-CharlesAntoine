import { createSlice } from "@reduxjs/toolkit";
import { type AuthentificationState } from "../authentificationState";
import { jwtDecode } from "jwt-decode";

const initialState: AuthentificationState = {
    accessToken: null,
    user: null,
    isAuth: false
};

const authentificationSlice = createSlice({
    name: 'authentification',
    initialState,
    reducers: {
      login: (state, action) => {
        const token = action.payload.accessToken;
        const decoded: any = jwtDecode(token);
        state.accessToken = token;
        state.user = {
          id: Number(decoded.id),
          username: decoded.username,
          role: decoded.role
        }
        state.isAuth = true;
      },
      logout: (state) => {
        state.accessToken = null;
        state.user = null;
        state.isAuth = false;
      },
    },
});

export const { login, logout } = authentificationSlice.actions;
export default authentificationSlice.reducer;
