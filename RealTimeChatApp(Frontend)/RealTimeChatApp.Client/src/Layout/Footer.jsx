// src/components/Layout/Footer.jsx
export default function Footer() {
  return (
    <footer className="bg-white shadow mt-20">
      <div className="max-w-7xl mx-auto px-6 py-6 flex justify-between items-center text-gray-500 text-sm">
        <p>© 2025 RealTimeChat. All rights reserved.</p>
        <div className="space-x-4">
          <a href="#" className="hover:text-blue-500 transition">Privacy</a>
          <a href="#" className="hover:text-blue-500 transition">Terms</a>
          <a href="#" className="hover:text-blue-500 transition">Contact</a>
        </div>
      </div>
    </footer>
  );
}
