import { Outlet, NavLink } from "react-router-dom";

export default function Website() {
  return (
    <section className="page">
      <div className="website-header">
        <p className="section-label">Website</p>
        <nav className="site-nav">
          <NavLink to="/website/translator">Translator</NavLink>
          <NavLink to="/website/live-voice-translator">Live Voice Translator</NavLink>
          <NavLink to="/website/about-us">About Us</NavLink>
         </nav>
      </div>

      <div className="website-main">
      <Outlet />
      </div>

      
    </section>
  )
}