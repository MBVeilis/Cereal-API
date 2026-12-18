import type { Cereal } from '../../api'
import './CerealManagerDialog.css'
import './CerealDialog.css'

type CerealManagerDialogProps = {
  cereals: Cereal[]
  busy: boolean
  canImport: boolean
  onClose: () => void
  onAdd: () => void
  onEdit: (cereal: Cereal) => void
  onSelect: (cereal: Cereal) => void
  onDelete: (cereal: Cereal) => void
  onImport: () => void
}

export function CerealManagerDialog({
  cereals,
  busy,
  canImport,
  onClose,
  onAdd,
  onEdit,
  onSelect,
  onDelete,
  onImport,
}: CerealManagerDialogProps) {
  return (
    <div className="modal-backdrop" onMouseDown={(event) => { if (event.target === event.currentTarget) onClose() }}>
      <section className="modal modal--manager" role="dialog" aria-modal="true" aria-labelledby="manager-title">
        <div className="modal-heading">
          <div><span className="eyebrow">THE PANTRY</span><h2 id="manager-title">Cereal management</h2></div>
          <button className="close-button" onClick={onClose} aria-label="Close">×</button>
        </div>
        <div className="manager-toolbar">
          <span>{cereals.length} cereals in your collection</span>
          <div>
            {canImport && <button className="button button--outline" disabled={busy} onClick={onImport}>↻ Import CSV</button>}
            <button className="button button--primary" onClick={onAdd}>＋ New cereal</button>
          </div>
        </div>
        <div className="table-wrap">
          <table>
            <thead><tr><th>Cereal</th><th>Maker</th><th>Type</th><th>Calories</th><th>Rating</th><th>Actions</th></tr></thead>
            <tbody>
              {cereals.map((cereal) => (
                <tr key={cereal.id}>
                  <td><button className="table-cereal-name" onClick={() => onSelect(cereal)}>{cereal.name}</button></td>
                  <td>{cereal.mfr}</td><td>{cereal.type === 'H' ? 'Hot' : 'Cold'}</td><td>{cereal.calories}</td><td>★ {cereal.rating.toFixed(1)}</td>
                  <td className="table-actions">
                    <button onClick={() => onEdit(cereal)}>Edit</button>
                    <button className="delete-action" disabled={busy} onClick={() => onDelete(cereal)}>Delete</button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </section>
    </div>
  )
}
