import { useState } from 'react'
import { api } from '../api'
import './CerealArtwork.css'

type CerealArtworkProps = {
  cerealId: number
  alt: string
  className: string
  loading?: 'eager' | 'lazy'
}

export function CerealArtwork({
  cerealId,
  alt,
  className,
  loading = 'lazy',
}: CerealArtworkProps) {
  const [unavailable, setUnavailable] = useState(false)

  if (unavailable) {
    return <span className="cereal-artwork-fallback" aria-hidden="true">🥣</span>
  }

  return (
    <img
      className={className}
      src={api.imageUrl(cerealId)}
      alt={alt}
      loading={loading}
      onError={() => setUnavailable(true)}
    />
  )
}
