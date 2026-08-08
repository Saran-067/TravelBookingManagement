import { createAction, props } from '@ngrx/store';
import { User, AuthResponse } from '../../core/models/models';

export const loginSuccess = createAction(
  '[Auth] Login Success',
  props<{ authResponse: AuthResponse }>()
);

export const logout = createAction('[Auth] Logout');

export const setAuthFromStorage = createAction(
  '[Auth] Set Auth From Storage',
  props<{ user: User | null; token: string | null }>()
);
