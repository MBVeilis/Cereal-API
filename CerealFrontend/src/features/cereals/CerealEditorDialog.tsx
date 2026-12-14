import { useState, type FormEvent } from 'react'
import type { CerealInput } from '../../api'
import { nutritionFields } from './cerealFields'
import './CerealEditorDialog.css'
import './CerealDialog.css'

type CerealEditorDialogProps = {
  initialCereal: CerealInput
  busy: boolean
  error: string
  onClose: () => void
  onSave: (cereal: CerealInput) => void
}

export function CerealEditorDialog({
  initialCereal,
  busy,
  error,
  onClose,
  onSave,
}: CerealEditorDialogProps) {
  const [cereal, setCereal] = useState(initialCereal)

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    onSave(cereal)
  }

  return (
    <div className="modal-backdrop modal-backdrop--front" onMouseDown={(event) => { if (event.target === event.currentTarget) onClose() }}>
      <section className="modal modal--form" role="dialog" aria-modal="true" aria-labelledby="form-title">
        <div className="modal-heading">
          <div><span className="eyebrow">{cereal.id ? 'A PANTRY FAVOURITE' : 'SOMETHING NEW'}</span><h2 id="form-title">{cereal.id ? 'Update cereal' : 'Add a cereal'}</h2></div>
          <button className="close-button" onClick={onClose} aria-label="Close">×</button>
        </div>
        <form onSubmit={handleSubmit}>
          <div className="form-grid">
            <label className="field field--span">
              <span>Name</span>
              <input required value={cereal.name} onChange={(event) => setCereal({ ...cereal, name: event.target.value })} />
            </label>
            <label className="field">
              <span>Maker code</span>
              <input required value={cereal.mfr} onChange={(event) => setCereal({ ...cereal, mfr: event.target.value })} placeholder="e.g. K" />
            </label>
            <label className="field">
              <span>Type</span>
              <select value={cereal.type} onChange={(event) => setCereal({ ...cereal, type: event.target.value })}>
                <option value="C">Cold</option><option value="H">Hot</option>
              </select>
            </label>
            {nutritionFields.map(([key, label, unit]) => (
              <label className="field" key={key}>
                <span>{label}{unit ? ` (${unit})` : ''}</span>
                <input
                  required
                  type="number"
                  step="any"
                  min="0"
                  value={cereal[key]}
                  onChange={(event) => setCereal({ ...cereal, [key]: Number(event.target.value) })}
                />
              </label>
            ))}
          </div>
          {error && <p className="form-error" role="alert">{error}</p>}
          <div className="modal-actions">
            <button type="button" className="button button--outline" onClick={onClose}>Cancel</button>
            <button className="button button--primary" disabled={busy}>{busy ? 'Saving…' : cereal.id ? 'Save changes' : 'Add to pantry'}</button>
          </div>
        </form>
      </section>
    </div>
  )
}
