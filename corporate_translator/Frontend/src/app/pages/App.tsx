import { NavLink, Route, Routes } from 'react-router-dom'
import './App.css'
import TranslatorComponent from '../../features/translator/pages/TranslatorComponent'

function App() {
  return (
    <div className="site-shell">
      <header className="site-header">
        <div className="site-header-inner">
          <div>
            <h1>Corporate Translator</h1>
          </div>

          <nav className="site-nav">
            <NavLink to="/Translator">Translator</NavLink>
          </nav>
        </div>
      </header>

      <main className="site-main">
        <Routes>
          <Route path="/Translator" element={<TranslatorComponent />} />
          {/* TO DO  */}
          
        </Routes>
      </main>

      <footer className="site-footer">
        <p>© 2026 Corporate Translator</p>
      </footer>
    </div>
  )
}

export default App
