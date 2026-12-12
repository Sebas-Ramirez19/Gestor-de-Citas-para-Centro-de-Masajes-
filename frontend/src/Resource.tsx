import { useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { api } from './api'

export type Field = { key: string; label: string; type?: 'text' | 'datetime' | 'select' | 'enum' | 'number'; ref?: string; optional?: boolean; options?: { value: number; label: string }[]; refLabel?: (r: Record<string, any>) => string }
type Row = Record<string, any>

const useList = (path: string) => useQuery({ queryKey: [path], queryFn: () => api<Row[]>(path) })
const fmt = (v: string) => new Date(v).toLocaleString('es-DO', { dateStyle: 'medium', timeStyle: 'short' })

const refText = (r: Row, f: Field) => (f.refLabel ? f.refLabel(r) : r.nombre)

function RefName({ id, f }: { id: number; f: Field }) {
    const { data } = useList(f.ref!)
    const r = data?.find(x => x.id === id)
    return <>{r ? refText(r, f) : '—'}</>
}

function Input({ f, value, onChange }: { f: Field; value: any; onChange: (v: any) => void }) {
    const { data } = useList(f.ref ?? '')
    if (f.type === 'enum') {
        const cur = f.options!.find(o => o.value === value || o.label === value)?.value
        return (
            <select value={cur ?? ''} onChange={e => onChange(Number(e.target.value))}>
                {f.options!.map(o => <option key={o.value} value={o.value}>{o.label}</option>)}
            </select>
        )
    }
    if (f.type === 'select')
        return (
            <select value={value ?? ''} required={!f.optional} onChange={e => onChange(e.target.value === '' ? undefined : Number(e.target.value))}>
                <option value="">Selecciona…</option>
                {data?.map(o => <option key={o.id} value={o.id}>{refText(o, f)}</option>)}
            </select>
        )
    if (f.type === 'number')
        return (
            <input
                type="number" min="0" step="any" required={!f.optional}
                value={value ?? ''}
                onChange={e => onChange(e.target.value === '' ? undefined : Number(e.target.value))}
            />
        )
    return (
        <input
            type={f.type === 'datetime' ? 'datetime-local' : 'text'} required={!f.optional}
            value={f.type === 'datetime' ? String(value ?? '').slice(0, 16) : value ?? ''}
            onChange={e => onChange(e.target.value)}
        />
    )
}
export default function Resource({ title, singular, path, fields, putWithoutId }: { title: string; singular: string; path: string; fields: Field[]; putWithoutId?: boolean }) {
  const qc = useQueryClient()
  const list = useList(path)
  const [edit, setEdit] = useState<Row | null>(null)
  const done = () => qc.invalidateQueries({ queryKey: [path] })

  const save = useMutation({
    mutationFn: (r: Row) => r.id
      ? api(putWithoutId ? path : `${path}/${r.id}`, { method: 'PUT', body: JSON.stringify(r) })
      : api(path, { method: 'POST', body: JSON.stringify(r) }),
    onSuccess: () => { done(); setEdit(null) },
  })
  const del = useMutation({ mutationFn: (id: number) => api(`${path}/${id}`, { method: 'DELETE' }), onSuccess: done })

  const dateKey = fields.find(f => f.type === 'datetime')?.key
    const rows = [...(list.data ?? [])]
    if (dateKey) rows.sort((a, b) => +new Date(a[dateKey]) - +new Date(b[dateKey]))


  return (
    <section>
      <header className="bar">
        <h2>{title}</h2>
        <button className="primary" onClick={() => { save.reset(); setEdit({}) }}>Nueva {singular}</button>
      </header>

      {list.isLoading && <p className="note">Cargando…</p>}
      {list.error && <p className="error">No se pudo cargar: {(list.error as Error).message}. Revisa que la API esté corriendo y que la ruta {path} exista.</p>}
      {list.data && rows.length === 0 && <p className="note">Aún no hay registros. Crea la primera {singular}.</p>}

      {rows.length > 0 && (
        <table>
          <thead><tr>{fields.map(f => <th key={f.key}>{f.label}</th>)}<th /></tr></thead>
          <tbody>
            {rows.map((r, i) => (
              <tr key={r.id ?? i}>
                {fields.map(f => (
                  <td key={f.key}>
                   {f.type === 'datetime' ? fmt(r[f.key]) : f.type === 'select' ? <RefName id={r[f.key]} f={f} /> : f.type === 'enum' ? (f.options!.find(o => o.value === r[f.key] || o.label === r[f.key])?.label ?? r[f.key]) : r[f.key]}</td>
                ))}
                <td className="actions">
                  <button onClick={() => { save.reset(); setEdit(r) }}>Editar</button>
                  <button className="danger" onClick={() => confirm(`¿Eliminar esta ${singular}?`) && del.mutate(r.id)}>Eliminar</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
      {del.error && <p className="error">{(del.error as Error).message}</p>}

      {edit && (
        <div className="overlay" onClick={() => setEdit(null)}>
          <form onClick={e => e.stopPropagation()} onSubmit={e => { e.preventDefault(); save.mutate(edit) }}>
            <h3>{edit.id ? `Editar ${singular}` : `Nueva ${singular}`}</h3>
            {fields.map(f => (
              <label key={f.key}>{f.label}
                <Input f={f} value={edit[f.key]} onChange={v => setEdit({ ...edit, [f.key]: v })} />
              </label>
            ))}
            {save.error && <p className="error">{(save.error as Error).message}</p>}
            <div className="actions">
              <button type="button" onClick={() => setEdit(null)}>Cancelar</button>
              <button className="primary" disabled={save.isPending}>{save.isPending ? 'Guardando…' : 'Guardar cambios'}</button>
            </div>
          </form>
        </div>
      )}
    </section>
  )
}
