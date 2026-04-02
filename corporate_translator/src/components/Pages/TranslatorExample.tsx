import { useState } from 'react';

export default function TranslatorExample() {
  const [input, setInput] = useState('');
  const [output, setOutput] = useState('');
  const [loading, setLoading] = useState(false);
  const [inputLength, setInputLength] = useState(0);
  const [copyStatus, setCopyStatus] = useState('');

  const copyToClipboard = async (text: string, label: string) => {
    if (!text.trim()) {
      setCopyStatus(`Nothing to copy from ${label}.`);
      return;
    }

    try {
      await navigator.clipboard.writeText(text);
      setCopyStatus(`${label} copied.`);
    } catch {
      setCopyStatus(`Could not copy ${label}.`);
    }
  };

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
        <strong><label htmlFor="input">Write a message you would like to translate (10-300 characters)</label></strong>
        <input
          type="text"
          id="input"
          name="input"
          maxLength={300}
          minLength={10}
          value={input}
          onChange={(e) => {
            setInput(e.target.value);
            setInputLength(e.target.value.length);
          }}
          placeholder="Enter text to translate"
        />
        <p>{inputLength}/300 characters</p>
        <div className="button-row">
          <button onClick={handleTranslate} disabled={loading}>
            {loading ? 'Translating...' : 'Translate'}
          </button>
          <button
            type="button"
            className="button-secondary"
            onClick={() => copyToClipboard(input, 'Input')}
            disabled={!input.trim()}
          >
            {copyStatus === 'Input copied.' ? 'Input Copied' : 'Copy input'}
          </button>
        </div>
      </div>

      <div className="output-window">
        <h3>Translated Text</h3>
        <p className="output-text">{output || 'Your translated text will appear here.'}</p>
        <div className="button-row">
          <button
            type="button"
            className="button-secondary"
            onClick={() => copyToClipboard(output, 'Output')}
            disabled={!output.trim()}
          >
            {copyStatus === 'Output copied.' ? 'Output Copied' : 'Copy output'}
          </button>
        </div>
        {copyStatus && <p className="copy-status">{copyStatus}</p>}
      </div>
    </section>
  )
}
