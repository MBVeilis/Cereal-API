import type { Cereal } from '../../api'
import './ConfirmDeleteDialog.css'
import './CerealDialog.css'

type ConfirmDeleteDialogProps = {
  cereal: Cereal
  busy: boolean
  error: string
  onCancel: () => void
  onConfirm: () => void
}

export function ConfirmDeleteDialog({
  cereal,
  busy,
  error,
  onCancel,
  onConfirm,
}: ConfirmDeleteDialogProps) {
  return (
    <div
      className="modal-backdrop modal-backdrop--confirm"
      onMouseDown={(event) => {
        if (!busy && event.target === event.currentTarget) onCancel()
      }}
    >
      <section
        className="modal modal--confirmation"
        role="alertdialog"
        aria-modal="true"
        aria-labelledby="delete-title"
        aria-describedby="delete-description"
      >
        <span className="confirmation-icon" aria-hidden="true">!</span>
        <h2 id="delete-title">Remove this cereal?</h2>
        <p id="delete-description">
          <strong>{cereal.name}</strong> will be permanently removed from your shelf.
        </p>
        {error && <p className="form-error" role="alert">{error}</p>}
        <div className="modal-actions">
          <button className="button button--outline" disabled={busy} onClick={onCancel}>Keep cereal</button>
          <button className="button button--danger" disabled={busy} onClick={onConfirm}>
            {busy ? 'Removing…' : 'Delete cereal'}
          </button>
        </div>
      </section>
    </div>
  )
}
