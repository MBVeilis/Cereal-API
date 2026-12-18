import type { Cereal } from '../../api'
import { CerealArtwork } from '../../components/CerealArtwork'
import './CerealCard.css'

type CerealCardProps = {
  cereal: Cereal
  index: number
  onSelect?: (cereal: Cereal) => void
}

export function CerealCard({ cereal, index, onSelect }: CerealCardProps) {
  const content = (
    <>
      <div className={`card-image card-image--${index % 4}`}>
        <span className="card-type">{cereal.type === 'H' ? 'HOT CEREAL' : 'COLD CEREAL'}</span>
        <CerealArtwork
          cerealId={cereal.id}
          alt={`${cereal.name} cereal`}
          className="card-artwork"
          loading="lazy"
        />
        {onSelect && <span className="card-arrow" aria-hidden="true">↗</span>}
      </div>
      <div className="card-copy">
        <div className="card-maker">{cereal.mfr}</div>
        <h3>{cereal.name}</h3>
        <div className="card-facts">
          <span><strong>{cereal.calories}</strong> kcal</span>
          <span><strong>{cereal.sugars}g</strong> sugar</span>
          <span className="rating"><span aria-hidden="true">★</span> {cereal.rating.toFixed(1)}</span>
        </div>
      </div>
    </>
  )

  if (!onSelect) {
    return <article className="cereal-card cereal-card--readonly">{content}</article>
  }

  return (
    <button className="cereal-card" onClick={() => onSelect(cereal)}>
      {content}
    </button>
  )
}
