import { NavLink, Outlet } from 'react-router-dom'


export default function Presentation() {
  return (
    <div className="site-shell">

        <div className="site-header-inner">
          <div>
            <h1>Presentation</h1>
            <h4>This part of the website is a legacy part for the Inlämningsuppgift 1: Setup. <br /> To explore the website, please navigate to the other section: Website via navigation in header.</h4>
          </div>

          <nav className="site-nav">
          <NavLink to="/presentation/buisness-plan" end>
            Affärsplan
          </NavLink>
          <NavLink to="/presentation/idea">Projektidé</NavLink>
          <NavLink to="/presentation/translator-example">
            Translator Example
          </NavLink>
          </nav>
        </div>

      <div className="site-main">
        <Outlet />
      </div>

    </div>
  )
}

