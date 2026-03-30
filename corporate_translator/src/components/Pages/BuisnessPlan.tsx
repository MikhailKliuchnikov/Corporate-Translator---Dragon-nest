import ImageWrapper from "../UI-components/ImageWrapper";
import TextBlock from "../UI-components/TextBlock";

export default function BusinessPlan() {
  return (
    <div className="business-plan">
      <h1>Affärsplan</h1>
      <TextBlock textHeader="Problemet" textContent="Här kommer jag beskriva problemet" />
      <ImageWrapper imageSrc="..." imageAlt="Problem image" imageCaption="Bild som illustrerar problemet" />

      <TextBlock textHeader="Lösningen" textContent="Här kommer jag beskriva lösningen" />
      <ImageWrapper imageSrc="..." imageAlt="Solution image" imageCaption="Bild som illustrerar lösningen" />

      <TextBlock textHeader="Målgruppen" textContent="Här kommer jag beskriva målgruppen" />
      <ImageWrapper imageSrc="..." imageAlt="Target audience image" imageCaption="Bild som illustrerar målgruppen" />

      <TextBlock textHeader="Revenue model" textContent="Här kommer jag beskriva hur tjänar vi pengar" />
      <ImageWrapper imageSrc="..." imageAlt="Revenue model image" imageCaption="Bild som illustrerar revenue model" />
    </div>
  )
}