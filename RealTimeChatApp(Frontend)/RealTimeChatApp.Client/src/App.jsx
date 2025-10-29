import Navbar from "./Layout/Navbar.jsx";
import HomePage from "./Home/HomePage.jsx";
import Footer from "./Layout/Footer.jsx";
import { AuthProvider } from "./context/AuthContext.jsx";

function App() {
  return (
    <AuthProvider>
      <div className="font-sans">
        <Navbar />
        <HomePage />
        <Footer />
      </div>
    </AuthProvider>
  );
}

export default App;
