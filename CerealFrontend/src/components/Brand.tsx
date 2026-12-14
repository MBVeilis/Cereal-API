import './Brand.css'

type BrandProps = {
  className?: string
}

export function Brand({ className = '' }: BrandProps) {
  return (
    <a className={`brand ${className}`.trim()} href="/" aria-label="Cereal Shelf home">
      <span className="brand-mark" aria-hidden="true">🥣</span>
      <span>Cereal <span className="brand-light">Shelf</span></span>
    </a>
  )
}
