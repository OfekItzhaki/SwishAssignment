import { createContext, useState, useCallback, type ReactNode } from 'react';

// ASP.NET uses full URI claim types in JWTs
const CLAIM_NAME_ID = 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier';
const CLAIM_NAME = 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name';
const CLAIM_GIVEN_NAME = 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname';

interface TokenPayload {
  [key: string]: string | number;
  exp: number;
}

export interface AuthState {
  token: string | null;
  customerId: number | null;
  username: string | null;
  firstName: string | null;
}

export interface AuthContextValue extends AuthState {
  login: (token: string) => void;
  logout: () => void;
  isAuthenticated: boolean;
}

export const AuthContext = createContext<AuthContextValue | null>(null);

function parseToken(token: string): TokenPayload | null {
  try {
    const payload = token.split('.')[1];
    const decoded = JSON.parse(atob(payload));
    return decoded as TokenPayload;
  } catch {
    return null;
  }
}

function extractState(token: string, payload: TokenPayload): AuthState {
  return {
    token,
    customerId: Number(payload[CLAIM_NAME_ID] ?? payload['sub'] ?? 0),
    username: String(payload[CLAIM_NAME] ?? payload['unique_name'] ?? ''),
    firstName: String(payload[CLAIM_GIVEN_NAME] ?? payload['given_name'] ?? ''),
  };
}

function loadFromStorage(): AuthState {
  const token = localStorage.getItem('token');
  if (!token) return { token: null, customerId: null, username: null, firstName: null };

  const payload = parseToken(token);
  if (!payload || payload.exp * 1000 < Date.now()) {
    localStorage.removeItem('token');
    return { token: null, customerId: null, username: null, firstName: null };
  }

  return extractState(token, payload);
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [state, setState] = useState<AuthState>(loadFromStorage);

  const login = useCallback((token: string) => {
    localStorage.setItem('token', token);
    const payload = parseToken(token);
    if (payload) {
      setState(extractState(token, payload));
    }
  }, []);

  const logout = useCallback(() => {
    localStorage.removeItem('token');
    setState({ token: null, customerId: null, username: null, firstName: null });
  }, []);

  const value: AuthContextValue = {
    ...state,
    login,
    logout,
    isAuthenticated: state.token !== null,
  };

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}
