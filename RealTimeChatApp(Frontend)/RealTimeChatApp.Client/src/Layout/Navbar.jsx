// src/components/Layout/Navbar.jsx
import { useState } from "react";
import Login from "../components/Login.jsx"; // ✅ fixed import path (adjust based on your folder structure)

export default function Navbar() {
  const [isOpen, setIsOpen] = useState(false);
  const [showLogin, setShowLogin] = useState(false);

  return (
    <>
      {/* Navbar */}
      <nav className="bg-white shadow-md sticky top-0 z-50">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="flex justify-between h-16 items-center">
            {/* Logo */}
            <div className="flex-shrink-0 text-2xl font-bold text-blue-500">
              RealTimeChat
            </div>

            {/* Desktop Menu */}
            <div className="hidden md:flex space-x-6 items-center">
              <a href="#" className="text-gray-700 hover:text-blue-500 transition">Home</a>
              <a href="#" className="text-gray-700 hover:text-blue-500 transition">Features</a>
              <a href="#" className="text-gray-700 hover:text-blue-500 transition">Pricing</a>
              <a href="#" className="text-gray-700 hover:text-blue-500 transition">Contact</a>
              <button
                onClick={() => setShowLogin(true)}
                className="bg-blue-500 text-white px-4 py-2 rounded hover:bg-blue-600 transition"
              >
                Login
              </button>
            </div>

            {/* Mobile Menu Button */}
            <div className="md:hidden flex items-center">
              <button
                onClick={() => setIsOpen(!isOpen)}
                className="text-gray-700 focus:outline-none"
              >
                <svg
                  className="w-6 h-6"
                  fill="none"
                  stroke="currentColor"
                  strokeWidth="2"
                  viewBox="0 0 24 24"
                >
                  {isOpen ? (
                    <path
                      strokeLinecap="round"
                      strokeLinejoin="round"
                      d="M6 18L18 6M6 6l12 12"
                    />
                  ) : (
                    <path
                      strokeLinecap="round"
                      strokeLinejoin="round"
                      d="M4 6h16M4 12h16M4 18h16"
                    />
                  )}
                </svg>
              </button>
            </div>
          </div>
        </div>

        {/* Mobile Dropdown */}
        {isOpen && (
          <div className="md:hidden px-4 pt-2 pb-4 space-y-2 bg-white shadow">
            <a href="#" className="block text-gray-700 hover:text-blue-500 transition">Home</a>
            <a href="#" className="block text-gray-700 hover:text-blue-500 transition">Features</a>
            <a href="#" className="block text-gray-700 hover:text-blue-500 transition">Pricing</a>
            <a href="#" className="block text-gray-700 hover:text-blue-500 transition">Contact</a>
            <button
              onClick={() => {
                setShowLogin(true);
                setIsOpen(false);
              }}
              className="w-full bg-blue-500 text-white px-4 py-2 rounded hover:bg-blue-600 transition"
            >
              Login
            </button>
          </div>
        )}
      </nav>

      {/* ✅ Login Modal */}
      {showLogin && (
        <div className="fixed inset-0 flex justify-center items-center bg-black bg-opacity-50 z-50">
          <div className="bg-white rounded-lg shadow-lg p-6 w-96 relative">
            <button
              onClick={() => setShowLogin(false)}
              className="absolute top-2 right-2 text-gray-500 hover:text-gray-700"
            >
              ✖
            </button>
            <Login />
          </div>
        </div>
      )}
    </>
  );
}
