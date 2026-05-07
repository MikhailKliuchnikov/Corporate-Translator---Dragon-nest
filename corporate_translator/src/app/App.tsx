import { NavLink, Route, Routes } from 'react-router-dom'
import './App.css'

function App() {
  return (
    <div className="site-shell">
      <header className="site-header">
        <div className="site-header-inner">
          <div>
            <h1>Corporate Translator</h1>
          </div>

          <nav className="site-nav">
          <NavLink to="/presentation" end>
            Presentation
          </NavLink>
          <NavLink to="/website">Website</NavLink>
         
          </nav>
        </div>
      </header>

      <main className="site-main">
        <Routes>


          
        </Routes>
      </main>

      <footer className="site-footer">
        <p>© 2026 Corporate Translator</p>
      </footer>
    </div>
  )
}

export default App
