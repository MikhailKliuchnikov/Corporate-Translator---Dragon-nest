import { useEffect, useState } from "react";


type SavedTranslation = {
  input: string;
  output: string;
};

const MOCK_TRANSLATION =
  "Yeah... we are definitely translating. Give us a moment while the corporate machine warms up.";

export default function Translator() {
  const [input, setInput] = useState("");
  const [output, setOutput] = useState("");
  const [loading, setLoading] = useState(false);
  const [lastTranslation, setLastTranslation] = useState<SavedTranslation>({
    input: "",
    output: "",
  });

  useEffect(() => {
    loadLastTranslation();
  }, []);

  const saveLastTranslation = (inputText: string, outputText: string) => {
    const translation = { input: inputText, output: outputText };
    localStorage.setItem("lastTranslation", JSON.stringify(translation));
    setLastTranslation(translation);
  };

  const loadLastTranslation = () => {
    const storedTranslation = localStorage.getItem("lastTranslation");

    if (storedTranslation) {
      setLastTranslation(JSON.parse(storedTranslation));
    }
  };

  const handleTranslate = (textInput: string) => {
    setLoading(true);

    setTimeout(() => {
      setOutput(MOCK_TRANSLATION);
      setLoading(false);
      saveLastTranslation(textInput, MOCK_TRANSLATION);
    }, 4000);
  };

  return (
    <>
      <h2>Text translator</h2>
      <section>
        <div className="translator-input">
          <p>Corporate to normal as well as vice versa!</p>
          <p>Any language works, but max input is 300 characters.</p>
          <label htmlFor="text-translator-input">Enter text:</label>
          <input
            id="text-translator-input"
            type="text"
            maxLength={300}
            minLength={5}
            placeholder="Your text here"
            value={input}
            onChange={(event) => setInput(event.target.value)}
          />
          <button onClick={() => handleTranslate(input)} disabled={loading || !input.trim()}>
            {loading ? "Translating..." : "Translate"}
          </button>
        </div>

        <div className="translator-output">
          {loading ? (
            <p>Translating...</p>
          ) : (
            <>
              <label htmlFor="translator-output-result">Translated text:</label>
              <h6 id="translator-output-result">
                {output || "Translation will appear here."}
              </h6>
            </>
          )}
        </div>

        <div>
          {lastTranslation.input || lastTranslation.output ? (
            <>
              <h3>Last translation:</h3>
              <p>
                <strong>Input:</strong> {lastTranslation.input}
              </p>
              <p>
                <strong>Output:</strong> {lastTranslation.output}
              </p>
            </>
          ) : (
            <p>Here we will display your last translation after you do any.</p>
          )}
        </div>
      </section>
    </>
  );
}
