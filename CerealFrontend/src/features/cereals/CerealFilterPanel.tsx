import { useState, type FormEvent } from 'react'
import type { Cereal, CerealFilters } from '../../api'
import { numericFilterFields } from './cerealFields'
import './CerealFilterPanel.css'

type CerealFilterPanelProps = {
  allCereals: Cereal[]
  onSearch: (filters: CerealFilters, name: string) => void
  onClear: () => void
}

export function CerealFilterPanel({ allCereals, onSearch, onClear }: CerealFilterPanelProps) {
  const [name, setName] = useState('')
  const [manufacturer, setManufacturer] = useState('')
  const [cerealType, setCerealType] = useState('')
  const [filterField, setFilterField] = useState('calories')
  const [filterOperator, setFilterOperator] = useState('lte')
  const [filterValue, setFilterValue] = useState('')
  const [minRating, setMinRating] = useState('')
  const [maxRating, setMaxRating] = useState('')
  const [sortBy, setSortBy] = useState('name')
  const [sortDirection, setSortDirection] = useState('ASC')

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const filters: CerealFilters = { sortBy, sortDirection }
    if (manufacturer) filters.mfr = manufacturer
    if (cerealType) filters.type = cerealType
    if (filterValue !== '') {
      filters[filterField] = filterValue
      filters[`${filterField}Operator`] = filterOperator
    }
    if (minRating !== '') filters.minRating = minRating
    if (maxRating !== '') filters.maxRating = maxRating
    onSearch(filters, name)
  }

  function handleClear() {
    setName('')
    setManufacturer('')
    setCerealType('')
    setFilterValue('')
    setMinRating('')
    setMaxRating('')
    setSortBy('name')
    setSortDirection('ASC')
    onClear()
  }

  return (
    <form className="filter-panel" onSubmit={handleSubmit}>
      <div className="filter-title">
        <span className="filter-icon" aria-hidden="true">⌕</span>
        <div><strong>Build your bowl</strong><span>Find a cereal that fits your morning</span></div>
      </div>
      <div className="filter-fields">
        <label className="field field--search">
          <span>Name</span>
          <input value={name} onChange={(event) => setName(event.target.value)} placeholder="Try “Cheerios”" />
        </label>
        <label className="field">
          <span>Maker</span>
          <select value={manufacturer} onChange={(event) => setManufacturer(event.target.value)}>
            <option value="">All makers</option>
            {Array.from(new Set(allCereals.map((cereal) => cereal.mfr))).sort().map((maker) => <option key={maker} value={maker}>{maker}</option>)}
          </select>
        </label>
        <label className="field">
          <span>Hot or cold</span>
          <select value={cerealType} onChange={(event) => setCerealType(event.target.value)}>
            <option value="">Any type</option>
            <option value="C">Cold cereal</option>
            <option value="H">Hot cereal</option>
          </select>
        </label>
        <label className="field">
          <span>Sort by</span>
          <select value={sortBy} onChange={(event) => setSortBy(event.target.value)}>
            <option value="name">Name</option>
            {numericFilterFields.map(([key, label]) => <option key={key} value={key}>{label}</option>)}
            <option value="mfr">Maker</option><option value="type">Type</option>
          </select>
        </label>
        <label className="field">
          <span>Direction</span>
          <select value={sortDirection} onChange={(event) => setSortDirection(event.target.value)}>
            <option value="ASC">Low to high</option><option value="DESC">High to low</option>
          </select>
        </label>
      </div>
      <div className="filter-advanced">
        <label className="field">
          <span>Nutrient</span>
          <select value={filterField} onChange={(event) => setFilterField(event.target.value)}>
            {numericFilterFields.map(([key, label]) => <option key={key} value={key}>{label}</option>)}
          </select>
        </label>
        <label className="field">
          <span>Condition</span>
          <select value={filterOperator} onChange={(event) => setFilterOperator(event.target.value)}>
            <option value="lte">At most</option><option value="gte">At least</option><option value="eq">Exactly</option>
          </select>
        </label>
        <label className="field">
          <span>Amount</span>
          <input type="number" step="any" value={filterValue} onChange={(event) => setFilterValue(event.target.value)} placeholder="Any amount" />
        </label>
        <label className="field">
          <span>Rating from</span>
          <input type="number" min="0" max="100" step="any" value={minRating} onChange={(event) => setMinRating(event.target.value)} placeholder="0" />
        </label>
        <label className="field">
          <span>Rating to</span>
          <input type="number" min="0" max="100" step="any" value={maxRating} onChange={(event) => setMaxRating(event.target.value)} placeholder="100" />
        </label>
        <div className="filter-buttons">
          <button className="button button--primary" type="submit">Find my cereal <span aria-hidden="true">→</span></button>
          <button className="reset-button" type="button" onClick={handleClear}>Clear</button>
        </div>
      </div>
    </form>
  )
}
