import { createReducer, on } from '@ngrx/store';
import { User } from '../../core/models/models';
import * as AuthActions from './auth.actions';

export interface AuthState {
  user: User | null;
  token: string | null;
  isAuthenticated: boolean;
}

export const initialState: AuthState = {
  user: null,
  token: null,
  isAuthenticated: false,
};

export const authReducer = createReducer(
  initialState,
  on(AuthActions.loginSuccess, (state, { authResponse }) => ({
    ...state,
    user: authResponse.user,
    token: authResponse.token,
    isAuthenticated: true,
  })),
  on(AuthActions.logout, (state) => ({
    ...state,
    user: null,
    token: null,
    isAuthenticated: false,
  })),
  on(AuthActions.setAuthFromStorage, (state, { user, token }) => ({
    ...state,
    user,
    token,
    isAuthenticated: !!token && !!user,
  }))
);
