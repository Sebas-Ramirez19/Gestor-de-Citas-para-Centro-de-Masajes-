export async function api<T = unknown>(path: string, init?: RequestInit): Promise<T> {
    const res = await fetch(path, { headers: { 'Content-Type': 'application/json' }, ...init })

    if (!res.ok) {
        const texto = await res.text()
        let mensaje = texto
        try {
            const json = JSON.parse(texto)
            mensaje = json.message ?? json.title ?? json.detail ?? texto
        } catch { /* era texto plano */ }
        throw new Error(mensaje || `Error ${res.status}`)
    }

    const text = await res.text()
    return (text ? JSON.parse(text) : undefined) as T
}

