import type { TranslationResponse } from "../types/translationTypes";
import { useState } from "react";

export function TranslationResultCard(data: TranslationResponse) {
  const [isUnfolded, setIsUnfolded] = useState(false);

  function toggleUnfold() {
    setIsUnfolded(!isUnfolded);
  }
  return (
    <>
      <div>
        <h2>Translation result:</h2>
        <p>
          <strong>
            Output: <br />
            {data.output ? data.output : "No output provided"}
          </strong>
        </p>
        <button onClick={toggleUnfold}>{isUnfolded ? "Hide details" : "Show details"}</button>
        {isUnfolded && (
          <div>
            <p>Given input: {data.given_input ? data.given_input : "No input provided"}</p>
            <p>Declared tone: {data.declared_tone ? data.declared_tone : "No tone provided"}</p>
            <p>Declared language: {data.declared_language ? data.declared_language : "No language provided"}</p>
            <p>Confirmed tone: {data.confirmed_tone ? data.confirmed_tone : "No tone confirmed"}</p>
            <p>Confirmed language: {data.confirmed_language ? data.confirmed_language : "No language confirmed"}</p>
            {data.error && <p style={{color: 'red'}}>Error: {data.error ? data.error : "No errors"}</p>}
          </div>
        )}
      </div>
    </>
  );
}
