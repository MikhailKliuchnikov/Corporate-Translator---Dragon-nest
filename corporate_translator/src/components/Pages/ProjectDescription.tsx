export default function ProjectDescription() {
  return (
    <section className="page">
      <div className="page-intro">
        <p className="section-label">Concept</p>
        <h2>Projektbeskrivning</h2>
      </div>

      <div className="section-block">
        <h3>What is corporate language?</h3>
        <p>
          Corporate language is a distinct variety of business speak, replete
          with buzzwords and jargon tailored to the corporate environment. It
          spans global offices and is characterized by its polished veneer and
          sometimes unintentionally comical turns of phrase. Written in the
          Latin alphabet, it thrives in meeting rooms, emails, and reports
          across industries. <br />
          <br />{" "}
          <strong>
            A fascinating fact is how it serves as both a barrier and a bridge;
          </strong>{" "}
          <br />
          While it can isolate those unfamiliar with its vernacular, it also
          unites professionals across global corporations, who find common
          ground in its universal vocabulary designed to drive productivity and
          innovation.
        </p>
      </div>

      <div className="section-block">
        <h3>Project description: MVP</h3>

        <div className="card">
          <h3>What is the MVP?</h3>
          <br />
          <p>
            Mininal Value Product of Corporate Translator is a ready-to-use web
            application that translates corporate language skriftlig and
            munligt. <br />
            <br />
            As well as a separate page providing an option for live-translation
            of meetings and calls (Zoom, Teams, Slack etc.) through
            API-integration. <br />
          </p>
          <br />
          <p>
            And it is going to provide a few additional features to enhance user
            experience and functionality. Like "chose a tone: analytical,
            casual, formal, satirical etc."
          </p>
        </div>

        <div className="split-grid">
          <div className="card">
            <h3>The written translation</h3>
            <br />
            <p>
              it's gonna be a "Google Translator"-like formed tool where you can
              input corporate language and get a clear translation and
              vise-versa.
            </p>
          </div>

          <div className="card">
            <h3>Live-translation</h3><br />
            <p>Connected to web-socket API, it will decrypt and translate speech in real-time.</p>
            <br />
            <p>Then transcriptions afterwards will be sent to AI with an appropriate prompt for further processing.</p>
            <p>AI will send back translated and refined text that we will insert into a live-translation device.</p>
          </div>

          <div className="card">
            <h3>API wrapper / Proxy / Middleware</h3>
            <br />
            <p>
              Build a backend that would allow people on their websites access the translation features of our product through API. <br /> It would be a simple wrapper/proxy/middleware that would take requests, send them to our AI, and return the translated text back to the user.
            </p>
          </div>

          <div className="card">
            <h3>In the future...</h3>
            <br />
            <ul>
              <li>Expand language support to include multiple languages and dialects.</li>
              <li>Integrate with more communication platforms for live translation.</li>
              <li>Enhance AI capabilities for more accurate and context-aware translations.</li>
              <li>Create a huge infrastructure of Corporate Translator as a mark</li>
              <li>Installable SaaS and mobile applications for broader accessibility.</li>
              <li>And so much more!</li>
            </ul>
          </div>
        </div>
      </div>
    </section>
  );
}
