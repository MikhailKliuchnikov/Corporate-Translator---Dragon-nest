import ImageWrapper from "../UI-components/ImageWrapper";
import TextBlock from "../UI-components/TextBlock";

export default function BusinessPlan() {
  return (
    <div className="business-plan">
      <h1>Affärsplan</h1>
      <TextBlock textHeader="What is Corporate Language" textContent={`Corporate language is a distinct variety of business speak, replete with buzzwords and jargon tailored to the corporate environment.
      It spans global offices and is characterized by its polished veneer and sometimes unintentionally comical turns of phrase. Written in the Latin alphabet, it thrives in meeting rooms, emails, and reports across industries.`} />
     
      <TextBlock textHeader="How it can be a problem" textContent={` A fascinating fact is how it serves as both a barrier and a bridge; while it can isolate those unfamiliar with its vernacular, it also unites professionals across global corporations, who find common ground in its universal vocabulary designed to drive productivity and innovation.`} />
      <ImageWrapper imageSrc="..." imageAlt="Problem image" imageCaption="Image illustrating the problem" />

      <TextBlock textHeader="Solution" textContent="The solution is a Software as a Service (SaaS) product designed to make corporate world transparent and reduce the barriers between different levels of understanding." />
      <ImageWrapper imageSrc="..." imageAlt="Solution image" imageCaption="Image illustrating the solution" />

      <TextBlock textHeader="Revenue Model" textContent="Here I will describe how we make money" />
      <ImageWrapper imageSrc="..." imageAlt="Revenue model image" imageCaption="Image illustrating the revenue model" />
    </div>
  )
}