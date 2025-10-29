// src/components/Home/HomePage.jsx
export default function HomePage() {
  return (
    <div className="bg-gray-50 min-h-screen">
      {/* Hero Section */}
      <section className="bg-white">
        <div className="max-w-7xl mx-auto px-6 py-20 flex flex-col md:flex-row items-center">
          <div className="md:w-1/2 mb-10 md:mb-0">
            <h1 className="text-4xl md:text-5xl font-bold text-gray-800 mb-6">Real-Time Chat App</h1>
            <p className="text-gray-600 mb-6">Connect instantly with agents and clients. Send messages, see typing indicators, and chat in real-time!</p>
            <button className="bg-blue-500 text-white px-6 py-3 rounded-lg hover:bg-blue-600 transition">Get Started</button>
          </div>
          <div className="md:w-1/2">
            <img src="https://cdn.dribbble.com/users/240201/screenshots/16559501/media/0f5f0d4d833d5f35c4a912f3f6a5123b.png" alt="chat illustration" className="rounded-lg shadow-lg" />
          </div>
        </div>
      </section>

      {/* Features Section */}
      <section className="py-20">
        <div className="max-w-7xl mx-auto px-6">
          <h2 className="text-3xl font-bold text-gray-800 mb-12 text-center">Features</h2>
          <div className="grid md:grid-cols-3 gap-10">
            <div className="bg-white p-6 rounded-xl shadow hover:shadow-lg transition">
              <h3 className="font-bold text-xl mb-3">Real-Time Messaging</h3>
              <p className="text-gray-600">Send and receive messages instantly with SignalR-powered real-time chat.</p>
            </div>
            <div className="bg-white p-6 rounded-xl shadow hover:shadow-lg transition">
              <h3 className="font-bold text-xl mb-3">Typing Indicators</h3>
              <p className="text-gray-600">See when the other user is typing, just like WhatsApp or iMessage.</p>
            </div>
            <div className="bg-white p-6 rounded-xl shadow hover:shadow-lg transition">
              <h3 className="font-bold text-xl mb-3">Secure & Scalable</h3>
              <p className="text-gray-600">All messages are stored securely and your chat experience scales seamlessly.</p>
            </div>
          </div>
        </div>
      </section>
    </div>
  );
}
