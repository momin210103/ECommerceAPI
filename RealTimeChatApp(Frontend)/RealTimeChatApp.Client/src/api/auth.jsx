import axios from "axios";
const API_URL = "https://localhost:5011/api/auth/";

export const login = async (email,password) =>{
    const res = await axios.post(`${API_URL}/login`,{email,password});
    return res.data;
}// Update the port to match your backend server

export const register = async (name, email, password) => {
  const res = await axios.post(`${API_URL}/register`, { name, email, password });
  return res.data;
};