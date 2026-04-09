import { useEffect, useState } from "react";

export default function TranslatorExample() {
  const [input, setInput] = useState("");
  const [output, setOutput] = useState("");
  const [loading, setLoading] = useState(false);
  const [inputLength, setInputLength] = useState(0);
  const [copyStatus, setCopyStatus] = useState("");

  useEffect(() => {
    loadLastTranslation();
  }, []);


  const saveTranslation = (inputText: string, outputText: string) => {
    localStorage.setItem("lastTranslation", JSON.stringify({ input: inputText, output: outputText }));
  };
  
  const loadLastTranslation = () => {
    const lastTranslation = localStorage.getItem("lastTranslation");
    if (lastTranslation) {
      const { input, output } = JSON.parse(lastTranslation);
      setInput(input);
      setOutput(output);
    }
  }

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

  const handleTranslate = async (textInput: string) => {
    setLoading(true);

    const response = await fetch("/api/translate", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ text: textInput }),
    });
    const data = await response.json();
    setOutput(data.output);
    setLoading(false);
    saveTranslation(input, data.output);
  };

  return (
    <section className="page">
      <div className="page-intro">
        <p className="section-label">Prototype</p>
        <h2>Translator Example</h2>
        <h2 style={{ color: "red" }}>Live-translator isn't available. This page is spared as legacy. Check out real translations on "Website" part of the application!</h2>
        <p>
          This prototype uses Gemini AI for translating Corporate Language into
          simpler text and vice versa. Try it out by entering some corporate jargon or a simple message to translate it in corporate speak!
         <br /> <strong>(btw the API is free so feel free to test it as much as you want, but it is limited to a certain amount of requests per minute, so if it doesn't work, just wait a bit and try again)</strong>
        </p>
      </div>

      <div className="translator-panel">
        <strong>
          <label htmlFor="input">
            Write a message you would like to translate (10-300 characters)
          </label>
        </strong>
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
          <button onClick={() => handleTranslate(input)} disabled={loading}>
            {loading ? "Translating..." : "Translate"}
          </button>
          <button
            type="button"
            className="button-secondary"
            onClick={() => copyToClipboard(input, "Input")}
            disabled={!input.trim()}
          >
            {copyStatus === "Input copied." ? "Input Copied" : "Copy input"}
          </button>
        </div>
      </div>

      <div className="output-window">
        <h3>Translated Text:</h3>
        <div className="output-result">
          <p className="output-text">
            {output || "Your translated text will appear here."}
          </p>
        </div>
        <div className="button-row">
          <button
            type="button"
            className="button-secondary"
            onClick={() => copyToClipboard(output, "Output")}
            disabled={!output.trim()}
          >
            {copyStatus === "Output copied." ? "Output Copied" : "Copy output"}
          </button>
        </div>
        {copyStatus && <p className="copy-status">{copyStatus}</p>}
      </div>
    </section>
  );
}
