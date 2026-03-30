import TextBlock from "../UI-components/TextBlock";
import ImageWrapper from "../UI-components/ImageWrapper";

export default function ProjectDescription() {
  return (
    <div className="project-description">
      <h1>Hur MVP:en ser ut?</h1>
      <h2>Projektbeskrivning</h2>
      <TextBlock textHeader="Projektbeskrivning" textContent="Här kommer jag beskriva hur MVP ser ut" />
      <ImageWrapper imageSrc="..." imageAlt="Project description image" imageCaption="Bild som illustrerar basic translation" />

      <TextBlock textHeader="Nästa steg" textContent="Här kommer jag beskriva nästa steg för projektet" />
      <ImageWrapper imageSrc="..." imageAlt="Next steps image" imageCaption="Senare kommer vi utveckla oss med live-översättning och etc..." />

      <TextBlock textHeader="Tech:" textContent="Appen använder API, React, TypeScript... etc" />
      <ImageWrapper imageSrc="..." imageAlt="Tech image" imageCaption="Bild som illustrerar teknologier som används" />
    </div>
  )
}