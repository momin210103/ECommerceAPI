import { createContext, useState, useContext } from "react";

const AuthContext = createContext();

export const AuthProvider = ({ children }) => {
  const [user, setUser] = useState(null);
  const [token, setToken] = useState(null);

  const loginUser = (data) => {
    setUser({ id: data.userId, name: data.name });
    setToken(data.token);
  };

  return (
    <AuthContext.Provider value={{ user, token, loginUser }}>
      {children}
    </AuthContext.Provider>
  );
};

export const useAuth = () => useContext(AuthContext);
