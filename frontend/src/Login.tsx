import { useState, type FormEvent } from "react";

// Conviene moverlo a api.ts más adelante
export async function authFetch(url: string, options: RequestInit = {}): Promise<Response> {
    const token = localStorage.getItem("token");

    const res = await fetch(url, {
        ...options,
        headers: {
            ...(options.headers || {}),
            ...(token ? { Authorization: `Bearer ${token}` } : {}),
        },
    });

    if (res.status === 401) {
        localStorage.removeItem("token");
        window.location.reload();
    }

    return res;
}

export default function Login({ onLogin }: { onLogin: () => void }) {
    const [nombreUsuario, setNombreUsuario] = useState("");
    const [password, setPassword] = useState("");
    const [error, setError] = useState("");
    const [cargando, setCargando] = useState(false);

    async function entrar(e: FormEvent) {
        e.preventDefault();
        setError("");
        setCargando(true);
        try {
            const res = await fetch("/api/usuarios/login", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({ nombreUsuario, password }),
            });

            if (res.ok) {
                const data = await res.json();
                localStorage.setItem("token", data.token);
                onLogin();
            } else {
                setError("Usuario o contraseña incorrectos");
            }
        } catch {
            setError("No se pudo conectar con el servidor");
        } finally {
            setCargando(false);
        }
    }

    return (
        <div className="login-page">
            <div className="login-card">
                <div className="login-brand">
                    <svg width="44" height="44" viewBox="0 0 44 44" aria-hidden="true">
                        <ellipse cx="22" cy="35" rx="16" ry="6" fill="#0e7c7b" />
                        <ellipse cx="22" cy="24" rx="12" ry="5" fill="#1d6f73" />
                        <ellipse cx="22" cy="14" rx="8" ry="4" fill="#4fa8a6" />
                    </svg>
                    <h2>GestiónVital</h2>
                    <p>Inicia sesión para continuar</p>
                </div>

                <form onSubmit={entrar}>
                    <label>Usuario
                        <input value={nombreUsuario} onChange={(e) => setNombreUsuario(e.target.value)} autoFocus required />
                    </label>
                    <label>Contraseña
                        <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} required />
                    </label>
                    {error && <p className="error">{error}</p>}
                    <button className="primary" disabled={cargando}>
                        {cargando ? "Entrando…" : "Entrar"}
                    </button>
                </form>
            </div>
        </div>
    );
}