import { useState } from 'react';

// My "bro" between api and frontend
declare const puter: any; 

export default function TranslatorExample() {
  const [input, setInput] = useState('');
  const [output, setOutput] = useState('');
  const [loading, setLoading] = useState(false);

  const handleTranslate = async () => {
  setLoading(true);
  
  const API_KEY = import.meta.env.VITE_GEMINI_KEY;
  const API_URL = `https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key=${API_KEY}`;

  try {
    const response = await fetch(API_URL, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        contents: [{
          parts: [{ text: `Översätt följande text (corporate-jargong till enkel tydlig språk och vise-versa) med användning av samma språk du fick. Svara bara översättning, inget mer. Text: "${input}"` }]
        }]
      })
    });

    const data = await response.json();
    const aiResponse = data.candidates[0].content.parts[0].text;
    setOutput(aiResponse);
  } catch (error) {
    setOutput("Error: Check console or API key.");
  } finally {
    setLoading(false);
  }
};
  
  return (
    <section className="page">
      <div className="page-intro">
        <p className="section-label">Prototype</p>
        <h2>Translator Example</h2>
        <p>
          This prototype uses Gemini AI for translating Corporate Language into
          simpler text and vice versa.
        </p>
      </div>

      <div className="translator-panel">
        <label htmlFor="input">Input</label>
        <input
          type="text"
          id="input"
          name="input"
          value={input}
          onChange={(e) => setInput(e.target.value)}
          placeholder="Enter text to translate"
        />
        <button onClick={handleTranslate} disabled={loading}>
          {loading ? 'Translating...' : 'Translate'}
        </button>
      </div>

      <div className="output-window">
        <h3>Translated Text</h3>
        <p className="output-text">{output || 'Your translated text will appear here.'}</p>
      </div>
    </section>
  )
}
