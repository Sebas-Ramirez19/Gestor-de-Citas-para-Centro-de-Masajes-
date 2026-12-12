import { NavLink, Navigate, Route, Routes } from 'react-router-dom'
import Resource from './Resource'
import { ROUTES as R } from './config'
import { useState } from 'react'
import Login from './Login'

const nav = [
    ['/citas', 'Citas'],
    ['/pacientes', 'Pacientes'],
    ['/doctores', 'Doctores'],
    ['/especialidades', 'Especialidades'],
    ['/servicios', 'Servicios'],
    ['/pagos', 'Pagos'],
]

export default function App() {
    const [logueado, setLogueado] = useState(!!localStorage.getItem('token'))

    if (!logueado) {
        return <Login onLogin={() => setLogueado(true)} />
    }

    function salir() {
        localStorage.removeItem('token')
        setLogueado(false)
    }

    return (
        <div className="shell">
            <aside>
                <h2>Gestion<br />Vital</h2>
                <nav>
                    {nav.map(([to, label]) => (
                        <NavLink key={to} to={to}>{label}</NavLink>
                    ))}
                </nav>
                <button onClick={salir}>Cerrar sesión</button>
            </aside>

            <main>
                <Routes>
                    <Route path="/" element={<Navigate to="/citas" replace />} />

                    <Route path="/citas" element={<Resource key="citas" title="Citas" singular="cita" path={R.citas} fields={[
                        { key: 'fecha', label: 'Fecha y hora', type: 'datetime' },
                        { key: 'pacienteId', label: 'Paciente', type: 'select', ref: R.pacientes },
                        { key: 'doctorId', label: 'Doctor', type: 'select', ref: R.doctores },
                        { key: 'motivo', label: 'Motivo', optional: true },
                        {
                            key: 'estado', label: 'Estado', type: 'enum', options: [
                                { value: 0, label: 'Programada' },
                                { value: 1, label: 'Completada' },
                                { value: 2, label: 'Cancelada' },
                            ]
                        },
                        { key: 'servicioId', label: 'Servicio', type: 'select', ref: R.servicios },
                    ]} />} />

                    <Route path="/pacientes" element={<Resource key="pacientes" title="Pacientes" singular="paciente" path={R.pacientes} fields={[
                        { key: 'nombre', label: 'Nombre' },
                    ]} />} />

                    <Route path="/doctores" element={<Resource key="doctores" title="Doctores" singular="doctor" path={R.doctores} fields={[
                        { key: 'nombre', label: 'Nombre' },
                        { key: 'especialidadesId', label: 'Especialidad', type: 'select', ref: R.especialidades },
                    ]} />} />

                    <Route path="/especialidades" element={<Resource key="especialidades" title="Especialidades" singular="especialidad" path={R.especialidades} putWithoutId fields={[
                        { key: 'nombre', label: 'Nombre' },
                    ]} />} />

                    <Route path="/servicios" element={<Resource key="servicios" title="Servicios" singular="servicio" path={R.servicios} fields={[
                        { key: 'nombre', label: 'Nombre' },
                        { key: 'duracionMinutos', label: 'Duración (min)', type: 'number' },
                        { key: 'precio', label: 'Precio', type: 'number' },
                    ]} />} />

                    <Route path="/pagos" element={<Resource key="pagos" title="Pagos" singular="pago" path={R.pagos} fields={[
                        {
                            key: 'citaId', label: 'Cita', type: 'select', ref: R.citas,
                            refLabel: c => `Cita #${c.id} · ${new Date(c.fecha).toLocaleString('es-DO', { dateStyle: 'medium', timeStyle: 'short' })}`
                        },
                        { key: 'monto', label: 'Monto', type: 'number' },
                        {
                            key: 'metodo', label: 'Método', type: 'enum', options: [
                                { value: 0, label: 'Efectivo' },
                                { value: 1, label: 'Tarjeta' },
                                { value: 2, label: 'Transferencia' },
                            ]
                        },
                        {
                            key: 'estado', label: 'Estado', type: 'enum', options: [
                                { value: 0, label: 'Pendiente' },
                                { value: 1, label: 'Pagado' },
                                { value: 2, label: 'Anulado' },
                            ]
                        },
                    ]} />} />
                </Routes>
            </main>
        </div>
    )
}