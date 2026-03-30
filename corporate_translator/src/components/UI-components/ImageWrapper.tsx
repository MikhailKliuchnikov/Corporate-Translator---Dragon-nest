type ImageWrapperProps = {
    imageSrc: string;
    imageAlt?: string;
    imageCaption?: string;
    customWidth?: string;
    customHeight?: string;
}

export default function ImageWrapper({ imageSrc, imageAlt = "Image description", imageCaption = "Image caption", customWidth = "200px", customHeight = "200px" }: ImageWrapperProps) {
    return ( <div className="image-wrapper">
    <img className="text-image" style={{ width: customWidth, height: customHeight }} src={imageSrc} alt={imageAlt} />
    <p className="image-caption">{imageCaption}</p>
    </div>)
}