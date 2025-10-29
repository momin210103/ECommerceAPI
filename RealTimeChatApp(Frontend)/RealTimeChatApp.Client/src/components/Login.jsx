import { useState } from "react";
import { login } from "../api/auth";
import { useAuth } from "../context/AuthContext";
import ChatWindow from "./ChatWindow.jsx";

export default function Login() {
  const { loginUser } = useAuth();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [isLoggedIn, setIsLoggedIn] = useState(false);


  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      const data = await login(email,password);
      loginUser(data);
      setIsLoggedIn(true);
      
    } catch (error) {
      console.error("Login failed:", error);
      alert("Login failed. Please check your credentials and try again.");
    }
    
  };
  if(isLoggedIn){
    return <ChatWindow />;
  }


  return (
    <div className="flex items-center justify-center min-h-[60vh] sm:min-h-[70vh] bg-gray-50 px-4 py-6 sm:p-0">
      <form
        onSubmit={handleSubmit}
        className="
          bg-white 
          w-full 
          max-w-sm 
          sm:max-w-md 
          md:max-w-lg 
          p-6 
          sm:p-8 
          rounded-xl 
          shadow-lg 
          border border-gray-100
        "
      >
        <h1 className="text-2xl sm:text-3xl font-bold mb-6 text-center text-blue-600">
          Login
        </h1>

        <div className="space-y-4">
          {/* Email */}
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              Email
            </label>
            <input
              type="email"
              placeholder="Enter your email"
              className="
                border 
                w-full 
                p-3 
                rounded-md 
                focus:outline-none 
                focus:ring-2 
                focus:ring-blue-400
                text-sm sm:text-base
              "
              value={email}
              onChange={(e) => setEmail(e.target.value)}
            />
          </div>

          {/* Password */}
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              Password
            </label>
            <input
              type="password"
              placeholder="Enter your password"
              className="
                border 
                w-full 
                p-3 
                rounded-md 
                focus:outline-none 
                focus:ring-2 
                focus:ring-blue-400
                text-sm sm:text-base
              "
              value={password}
              onChange={(e) => setPassword(e.target.value)}
            />
          </div>
        </div>

        {/* Submit Button */}
        <button
          type="submit"
          className="
            w-full 
            bg-blue-600 
            text-white 
            py-3 
            mt-6 
            rounded-md 
            text-sm sm:text-base 
            font-medium 
            hover:bg-blue-700 
            transition
          "
        >
          Login
        </button>

        {/* Optional: Forgot Password link */}
        <p className="text-center text-sm text-gray-500 mt-4">
          Forgot your password?{" "}
          <a href="#" className="text-blue-500 hover:underline">
            Reset here
          </a>
        </p>
      </form>
    </div>
  );
}
