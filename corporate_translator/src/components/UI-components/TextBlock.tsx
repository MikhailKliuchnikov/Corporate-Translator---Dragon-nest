type TextBlockProps = {
    textHeader: string;
    textContent: string;
}

export default function TextBlock({ textHeader, textContent }: TextBlockProps) {
    return ( <>
    <h2 className="text-header">{textHeader}</h2>
    <p className="text-content">{textContent}</p>
    </>)
}