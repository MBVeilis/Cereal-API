import './ShelfArt.css'

type ShelfArtProps = {
  variant: 'hero' | 'login'
}

const heroRows = [
  [
    { label: 'OATS', tone: 'sage' },
    { label: 'PUFFS', tone: 'coral' },
    { label: 'HONEY', tone: 'cream' },
  ],
  [
    { label: 'FLAKES', tone: 'gold' },
    { label: 'BRAN', tone: 'mint' },
    { label: 'BERRY', tone: 'rose' },
    { label: 'OATS', tone: 'sage' },
  ],
]

const loginRows = [
  [
    { label: 'PUFFS', tone: 'coral' },
    { label: 'OATS', tone: 'sage' },
    { label: 'FLAKES', tone: 'gold' },
    { label: 'BERRY', tone: 'rose' },
  ],
  [
    { label: 'BRAN', tone: 'mint' },
    { label: 'HONEY', tone: 'cream' },
    { label: 'PUFFS', tone: 'coral' },
    { label: 'OATS', tone: 'sage' },
    { label: 'FLAKES', tone: 'gold' },
  ],
]

export function ShelfArt({ variant }: ShelfArtProps) {
  const rows = variant === 'hero' ? heroRows : loginRows

  return (
    <div className={`shelf-scene shelf-scene--${variant}`} aria-hidden="true">
      {rows.map((boxes, index) => (
        <div className={`shelf-row shelf-row--${index === 0 ? 'top' : 'bottom'}`} key={index}>
          {boxes.map((box, boxIndex) => (
            <span className={`shelf-box shelf-box--${box.tone}`} key={`${box.label}-${boxIndex}`}>
              <i>{box.label}</i>
            </span>
          ))}
        </div>
      ))}
      <div className="shelf-plank shelf-plank--top" />
      <div className="shelf-plank shelf-plank--bottom" />
      {variant === 'hero' && (
        <>
          <span className="floating floating--one">✳</span>
          <span className="floating floating--two">✦</span>
          <span className="floating floating--three">✳</span>
        </>
      )}
    </div>
  )
}
