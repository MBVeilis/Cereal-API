import type { Cereal } from '../../api'
import { CerealArtwork } from '../../components/CerealArtwork'
import { nutritionFields } from './cerealFields'
import './CerealDetailDialog.css'
import './CerealDialog.css'

type CerealDetailDialogProps = {
  cereal: Cereal
  loading: boolean
  onClose: () => void
}

export function CerealDetailDialog({ cereal, loading, onClose }: CerealDetailDialogProps) {
  return (
    <div className="modal-backdrop modal-backdrop--front" onMouseDown={(event) => { if (event.target === event.currentTarget) onClose() }}>
      <section className="modal modal--detail" role="dialog" aria-modal="true" aria-labelledby="detail-title">
        <button className="close-button detail-close" onClick={onClose} aria-label="Close">×</button>
        {loading ? (
          <div className="empty-state"><span className="loading-bowl">🥣</span><p>Fetching the good stuff…</p></div>
        ) : (
          <>
            <div className="detail-image">
              <CerealArtwork
                cerealId={cereal.id}
                alt={`${cereal.name} cereal`}
                className="detail-artwork"
                loading="eager"
              />
            </div>
            <div className="detail-copy">
              <span className="eyebrow">{cereal.mfr} · {cereal.type === 'H' ? 'HOT CEREAL' : 'COLD CEREAL'}</span>
              <h2 id="detail-title">{cereal.name}</h2>
              <p className="detail-rating"><span aria-hidden="true">★</span> {cereal.rating.toFixed(1)} <small>community rating</small></p>
              <h3>What’s in the bowl</h3>
              <div className="nutrition-grid">
                {nutritionFields.map(([key, label, unit]) => (
                  <div key={key}><strong>{cereal[key]}{unit && <small> {unit}</small>}</strong><span>{label}</span></div>
                ))}
              </div>
            </div>
          </>
        )}
      </section>
    </div>
  )
}
