import { useEffect, useState } from "react";

function Dashboard() {
  const [movimientos, setMovimientos] = useState([]);
  const [categorias, setCategorias] = useState([]);
  const [mostrarFormulario, setMostrarFormulario] = useState(false);
  const [modoEdicion, setModoEdicion] = useState(false);
  const [idMovimientoEditando, setIdMovimientoEditando] = useState(null);

  const [fechaMovimiento, setFechaMovimiento] = useState("");
  const [monto, setMonto] = useState("");
  const [descripcion, setDescripcion] = useState("");
  const [estado, setEstado] = useState("Pagado");
  const [idCategoria, setIdCategoria] = useState("");
  const [idTipoMovimiento, setIdTipoMovimiento] = useState("1");

  const [busqueda, setBusqueda] = useState("");
  const [filtroTipo, setFiltroTipo] = useState("Todos");
  const [filtroEstado, setFiltroEstado] = useState("Todos");
  const [rolUsuario, setRolUsuario] = useState("");

  useEffect(() => {
    obtenerMovimientos();
    obtenerCategorias();
    setRolUsuario(obtenerRolDesdeToken());
  }, []);

  const obtenerRolDesdeToken = () => {
    try {
      const token = localStorage.getItem("token");
      if (!token) return "";

      const payload = JSON.parse(atob(token.split(".")[1]));

      return (
        payload.role ||
        payload["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] ||
        payload["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/role"] ||
        ""
      );
    } catch {
      return "";
    }
  };

  const esMiembro = rolUsuario === "Miembro";

  const obtenerMovimientos = async () => {
    try {
      const token = localStorage.getItem("token");

      const response = await fetch("https://localhost:7260/api/movimiento", {
        headers: {
          Authorization: "Bearer " + token
        }
      });

      if (!response.ok) {
        alert("Error al obtener movimientos");
        return;
      }

      const data = await response.json();
      setMovimientos(Array.isArray(data) ? data : []);
    } catch (error) {
      console.error(error);
      alert("Error de conexión al obtener movimientos");
    }
  };

  const obtenerCategorias = async () => {
    try {
      const token = localStorage.getItem("token");

      const response = await fetch("https://localhost:7260/api/categoria", {
        headers: {
          Authorization: "Bearer " + token
        }
      });

      if (!response.ok) {
        alert("Error al obtener categorías");
        return;
      }

      const data = await response.json();
      setCategorias(Array.isArray(data) ? data : []);
    } catch (error) {
      console.error(error);
      alert("Error de conexión al obtener categorías");
    }
  };

  const limpiarFormulario = () => {
    setFechaMovimiento("");
    setMonto("");
    setDescripcion("");
    setEstado("Pagado");
    setIdCategoria("");
    setIdTipoMovimiento("1");
    setModoEdicion(false);
    setIdMovimientoEditando(null);
  };

  const abrirNuevoMovimiento = () => {
    limpiarFormulario();
    setMostrarFormulario(true);
  };

  const editarMovimiento = (movimiento) => {
    setModoEdicion(true);
    setIdMovimientoEditando(movimiento.idMovimiento);
    setFechaMovimiento(
      movimiento.fechaMovimiento
        ? new Date(movimiento.fechaMovimiento).toISOString().slice(0, 16)
        : ""
    );
    setMonto(movimiento.monto);
    setDescripcion(movimiento.descripcion || "");
    setEstado(movimiento.estado || "Pagado");
    setIdCategoria(String(movimiento.idCategoria));
    setIdTipoMovimiento(String(movimiento.idTipoMovimiento));
    setMostrarFormulario(true);
  };

  const guardarMovimiento = async (e) => {
    e.preventDefault();

    if (!fechaMovimiento || !monto || !descripcion || !idCategoria || !idTipoMovimiento) {
      alert("Completa todos los campos obligatorios");
      return;
    }

    if (Number(monto) <= 0) {
      alert("El monto debe ser mayor a 0");
      return;
    }

    try {
      const token = localStorage.getItem("token");

      const body = {
        fechaMovimiento,
        monto: Number(monto),
        descripcion,
        estado,
        idCategoria: Number(idCategoria),
        idTipoMovimiento: Number(idTipoMovimiento)
      };

      const url = modoEdicion
        ? `https://localhost:7260/api/movimiento/${idMovimientoEditando}`
        : "https://localhost:7260/api/movimiento";

      const method = modoEdicion ? "PUT" : "POST";

      const response = await fetch(url, {
        method,
        headers: {
          "Content-Type": "application/json",
          Authorization: "Bearer " + token
        },
        body: JSON.stringify(body)
      });

      if (!response.ok) {
        const errorText = await response.text();
        console.error("Error al guardar:", errorText);
        alert("No se pudo guardar el movimiento");
        return;
      }

      alert(
        modoEdicion
          ? "Movimiento actualizado correctamente"
          : "Movimiento registrado correctamente"
      );

      limpiarFormulario();
      setMostrarFormulario(false);
      await obtenerMovimientos();
    } catch (error) {
      console.error(error);
      alert("Error de conexión al guardar movimiento");
    }
  };

  const eliminarMovimiento = async (idMovimiento) => {
    const confirmado = window.confirm("¿Deseas eliminar este movimiento?");
    if (!confirmado) return;

    try {
      const token = localStorage.getItem("token");

      const response = await fetch(`https://localhost:7260/api/movimiento/${idMovimiento}`, {
        method: "DELETE",
        headers: {
          Authorization: "Bearer " + token
        }
      });

      if (!response.ok) {
        const errorText = await response.text();
        console.error("Error al eliminar:", errorText);
        alert("No se pudo eliminar el movimiento");
        return;
      }

      alert("Movimiento eliminado correctamente");
      await obtenerMovimientos();
    } catch (error) {
      console.error(error);
      alert("Error de conexión al eliminar movimiento");
    }
  };

  const cerrarSesion = () => {
    localStorage.removeItem("token");
    window.location.href = "/";
  };

  const totalIngresos = movimientos
    .filter((m) => m.idTipoMovimiento === 1)
    .reduce((acc, item) => acc + Number(item.monto), 0);

  const totalEgresos = movimientos
    .filter((m) => m.idTipoMovimiento === 2)
    .reduce((acc, item) => acc + Number(item.monto), 0);

  const saldo = totalIngresos - totalEgresos;

  const categoriasFiltradas = [
    ...new Map(
      categorias
        .filter((c) => c.estado === "Activo")
        .map((c) => [c.nombre?.trim().toLowerCase(), c])
    ).values()
  ];

  const obtenerNombreCategoria = (idCategoriaMovimiento) => {
    const categoria = categorias.find(
      (c) => Number(c.idCategoria) === Number(idCategoriaMovimiento)
    );
    return categoria ? categoria.nombre : "-";
  };

  const movimientosFiltrados = movimientos.filter((m) => {
    const texto = busqueda.toLowerCase().trim();

    const coincideBusqueda =
      texto === "" ||
      (m.descripcion || "").toLowerCase().includes(texto) ||
      obtenerNombreCategoria(m.idCategoria).toLowerCase().includes(texto) ||
      (m.estado || "").toLowerCase().includes(texto) ||
      (m.idTipoMovimiento === 1 ? "ingreso" : "egreso").includes(texto);

    const coincideTipo =
      filtroTipo === "Todos" ||
      (filtroTipo === "Ingreso" && m.idTipoMovimiento === 1) ||
      (filtroTipo === "Egreso" && m.idTipoMovimiento === 2);

    const coincideEstado =
      filtroEstado === "Todos" ||
      m.estado === filtroEstado;

    return coincideBusqueda && coincideTipo && coincideEstado;
  });

  return (
    <div style={styles.page}>
      <div style={styles.header}>
        <div>
          <h1 style={styles.title}>Panel Financiero</h1>
          <p style={styles.subtitle}>Resumen general de ingresos y egresos</p>
        </div>

        <div style={styles.headerButtons}>
          {!esMiembro && (
            <button onClick={abrirNuevoMovimiento} style={styles.primaryButton}>
              + Nuevo Movimiento
            </button>
          )}

          <button onClick={cerrarSesion} style={styles.dangerButton}>
            Cerrar sesión
          </button>
        </div>
      </div>

      {mostrarFormulario && !esMiembro && (
        <div style={styles.modalOverlay}>
          <div style={styles.modalBox}>
            <div style={styles.modalHeader}>
              <div>
                <h3 style={styles.formTitle}>
                  {modoEdicion ? "Editar Movimiento" : "Registrar Movimiento"}
                </h3>
                <p style={styles.modalSubtitle}>
                  Complete los datos del movimiento financiero
                </p>
              </div>

              <button
                type="button"
                onClick={() => {
                  setMostrarFormulario(false);
                  limpiarFormulario();
                }}
                style={styles.modalCloseButton}
              >
                ✕
              </button>
            </div>

            <form onSubmit={guardarMovimiento}>
              <div style={styles.formGrid}>
                <div>
                  <label style={styles.label}>Fecha y hora</label>
                  <input
                    type="datetime-local"
                    value={fechaMovimiento}
                    onChange={(e) => setFechaMovimiento(e.target.value)}
                    style={styles.input}
                  />
                </div>

                <div>
                  <label style={styles.label}>Monto</label>
                  <input
                    type="number"
                    step="0.01"
                    value={monto}
                    onChange={(e) => setMonto(e.target.value)}
                    style={styles.input}
                  />
                </div>

                <div>
                  <label style={styles.label}>Descripción</label>
                  <input
                    type="text"
                    value={descripcion}
                    onChange={(e) => setDescripcion(e.target.value)}
                    style={styles.input}
                  />
                </div>

                <div>
                  <label style={styles.label}>Estado</label>
                  <select
                    value={estado}
                    onChange={(e) => setEstado(e.target.value)}
                    style={styles.input}
                  >
                    <option value="Pagado">Pagado</option>
                    <option value="Pendiente">Pendiente</option>
                    <option value="Anulado">Anulado</option>
                  </select>
                </div>

                <div>
                  <label style={styles.label}>Tipo de Movimiento</label>
                  <select
                    value={idTipoMovimiento}
                    onChange={(e) => {
                      setIdTipoMovimiento(e.target.value);
                      setIdCategoria("");
                    }}
                    style={styles.input}
                  >
                    <option value="1">Ingreso</option>
                    <option value="2">Egreso</option>
                  </select>
                </div>

                <div>
                  <label style={styles.label}>Categoría</label>
                  <select
                    value={idCategoria}
                    onChange={(e) => setIdCategoria(e.target.value)}
                    style={styles.input}
                  >
                    <option value="">Seleccione una categoría</option>
                    {categoriasFiltradas.map((categoria) => (
                      <option key={categoria.idCategoria} value={categoria.idCategoria}>
                        {categoria.nombre}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              <div style={styles.modalActions}>
                <button
                  type="button"
                  onClick={() => {
                    setMostrarFormulario(false);
                    limpiarFormulario();
                  }}
                  style={styles.secondaryButton}
                >
                  Cancelar
                </button>

                <button type="submit" style={styles.saveButton}>
                  {modoEdicion ? "Actualizar Movimiento" : "Guardar Movimiento"}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      <div style={styles.cardsGrid}>
        <div style={{ ...styles.card, ...styles.cardIngresos }}>
          <p style={styles.cardLabel}>Total Ingresos</p>
          <h2 style={styles.cardValue}>S/ {totalIngresos.toFixed(2)}</h2>
        </div>

        <div style={{ ...styles.card, ...styles.cardEgresos }}>
          <p style={styles.cardLabel}>Total Egresos</p>
          <h2 style={styles.cardValue}>S/ {totalEgresos.toFixed(2)}</h2>
        </div>

        <div style={{ ...styles.card, ...styles.cardSaldo }}>
          <p style={styles.cardLabel}>Saldo</p>
          <h2 style={styles.cardValue}>S/ {saldo.toFixed(2)}</h2>
        </div>
      </div>

      <div style={styles.filtersContainer}>
        <input
          type="text"
          placeholder="Buscar por descripción, categoría, estado o tipo..."
          value={busqueda}
          onChange={(e) => setBusqueda(e.target.value)}
          style={styles.filterInput}
        />

        <select
          value={filtroTipo}
          onChange={(e) => setFiltroTipo(e.target.value)}
          style={styles.filterSelect}
        >
          <option value="Todos">Todos los tipos</option>
          <option value="Ingreso">Ingreso</option>
          <option value="Egreso">Egreso</option>
        </select>

        <select
          value={filtroEstado}
          onChange={(e) => setFiltroEstado(e.target.value)}
          style={styles.filterSelect}
        >
          <option value="Todos">Todos los estados</option>
          <option value="Pagado">Pagado</option>
          <option value="Pendiente">Pendiente</option>
          <option value="Anulado">Anulado</option>
        </select>
      </div>

      <div style={styles.tableContainer}>
        <h3 style={styles.sectionTitle}>Lista de Movimientos</h3>

        {movimientosFiltrados.length === 0 ? (
          <p style={styles.emptyText}>No hay movimientos para mostrar</p>
        ) : (
          <table style={styles.table}>
            <thead>
              <tr style={styles.tableHeadRow}>
                <th style={styles.thStyle}>Descripción</th>
                <th style={styles.thStyle}>Monto</th>
                <th style={styles.thStyle}>Tipo</th>
                <th style={styles.thStyle}>Categoría</th>
                <th style={styles.thStyle}>Estado</th>
                <th style={styles.thStyle}>Fecha</th>
                {!esMiembro && <th style={styles.thStyle}>Acciones</th>}
              </tr>
            </thead>
            <tbody>
              {movimientosFiltrados.map((m, index) => (
                <tr
                  key={m.idMovimiento}
                  style={index % 2 === 0 ? styles.rowEven : styles.rowOdd}
                >
                  <td style={styles.tdStyle}>{m.descripcion}</td>
                  <td style={styles.tdStyle}>S/ {Number(m.monto).toFixed(2)}</td>
                  <td style={styles.tdStyle}>
                    {m.idTipoMovimiento === 1 ? "Ingreso" : "Egreso"}
                  </td>
                  <td style={styles.tdStyle}>
                    {obtenerNombreCategoria(m.idCategoria)}
                  </td>
                  <td style={styles.tdStyle}>{m.estado}</td>
                  <td style={styles.tdStyle}>
                    {m.fechaMovimiento
                      ? new Date(m.fechaMovimiento).toLocaleDateString()
                      : "-"}
                  </td>

                  {!esMiembro && (
                    <td style={styles.tdStyle}>
                      <div style={styles.actionButtons}>
                        <button
                          onClick={() => editarMovimiento(m)}
                          style={styles.editButton}
                        >
                          Editar
                        </button>
                        <button
                          onClick={() => eliminarMovimiento(m.idMovimiento)}
                          style={styles.deleteButton}
                        >
                          Eliminar
                        </button>
                      </div>
                    </td>
                  )}
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>
    </div>
  );
}

const styles = {
  page: {
    minHeight: "100vh",
    backgroundColor: "#f1f5f9",
    padding: "30px",
    fontFamily: "'Segoe UI', Tahoma, Geneva, Verdana, sans-serif",
    color: "#0f172a"
  },
  header: {
    display: "flex",
    justifyContent: "space-between",
    alignItems: "flex-start",
    marginBottom: "28px",
    flexWrap: "wrap",
    gap: "16px"
  },
  title: {
    margin: 0,
    fontSize: "32px",
    fontWeight: "700",
    color: "#0f172a"
  },
  subtitle: {
    marginTop: "8px",
    marginBottom: 0,
    color: "#64748b",
    fontSize: "15px"
  },
  headerButtons: {
    display: "flex",
    gap: "12px",
    flexWrap: "wrap"
  },
  primaryButton: {
    padding: "12px 18px",
    border: "none",
    borderRadius: "10px",
    backgroundColor: "#1d4ed8",
    color: "#ffffff",
    cursor: "pointer",
    fontWeight: "600",
    boxShadow: "0 4px 10px rgba(29, 78, 216, 0.25)"
  },
  dangerButton: {
    padding: "12px 18px",
    border: "none",
    borderRadius: "10px",
    backgroundColor: "#dc2626",
    color: "#ffffff",
    cursor: "pointer",
    fontWeight: "600",
    boxShadow: "0 4px 10px rgba(220, 38, 38, 0.20)"
  },
  modalOverlay: {
    position: "fixed",
    top: 0,
    left: 0,
    width: "100%",
    height: "100%",
    backgroundColor: "rgba(15, 23, 42, 0.45)",
    display: "flex",
    justifyContent: "center",
    alignItems: "center",
    zIndex: 9999,
    padding: "20px",
    backdropFilter: "blur(4px)"
  },
  modalBox: {
    width: "100%",
    maxWidth: "900px",
    backgroundColor: "#ffffff",
    borderRadius: "22px",
    padding: "28px",
    boxShadow: "0 24px 60px rgba(15, 23, 42, 0.25)",
    border: "1px solid #e2e8f0",
    maxHeight: "90vh",
    overflowY: "auto"
  },
  modalHeader: {
    display: "flex",
    justifyContent: "space-between",
    alignItems: "flex-start",
    gap: "16px",
    marginBottom: "22px"
  },
  modalSubtitle: {
    margin: "6px 0 0 0",
    color: "#64748b",
    fontSize: "14px"
  },
  modalCloseButton: {
    border: "none",
    backgroundColor: "#f1f5f9",
    color: "#0f172a",
    width: "40px",
    height: "40px",
    borderRadius: "10px",
    cursor: "pointer",
    fontSize: "18px",
    fontWeight: "700"
  },
  formTitle: {
    marginTop: 0,
    marginBottom: "6px",
    fontSize: "22px",
    color: "#0f172a"
  },
  formGrid: {
    display: "grid",
    gridTemplateColumns: "repeat(auto-fit, minmax(260px, 1fr))",
    gap: "18px"
  },
  label: {
    display: "block",
    marginBottom: "8px",
    fontWeight: "600",
    color: "#334155"
  },
  input: {
    width: "100%",
    padding: "12px 14px",
    borderRadius: "10px",
    border: "1px solid #cbd5e1",
    boxSizing: "border-box",
    fontSize: "14px",
    backgroundColor: "#f8fafc",
    outline: "none"
  },
  modalActions: {
    display: "flex",
    justifyContent: "flex-end",
    gap: "12px",
    marginTop: "24px",
    flexWrap: "wrap"
  },
  secondaryButton: {
    padding: "12px 18px",
    border: "1px solid #cbd5e1",
    borderRadius: "10px",
    backgroundColor: "#ffffff",
    color: "#334155",
    cursor: "pointer",
    fontWeight: "600"
  },
  saveButton: {
    padding: "12px 20px",
    border: "none",
    borderRadius: "10px",
    backgroundColor: "#0f766e",
    color: "#ffffff",
    cursor: "pointer",
    fontWeight: "600",
    boxShadow: "0 4px 10px rgba(15, 118, 110, 0.22)"
  },
  cardsGrid: {
    display: "grid",
    gridTemplateColumns: "repeat(auto-fit, minmax(240px, 1fr))",
    gap: "18px",
    marginBottom: "28px"
  },
  card: {
    padding: "24px",
    borderRadius: "18px",
    backgroundColor: "#ffffff",
    boxShadow: "0 8px 24px rgba(15, 23, 42, 0.06)",
    border: "1px solid #e2e8f0"
  },
  cardIngresos: {
    borderLeft: "6px solid #16a34a"
  },
  cardEgresos: {
    borderLeft: "6px solid #dc2626"
  },
  cardSaldo: {
    borderLeft: "6px solid #2563eb"
  },
  cardLabel: {
    margin: 0,
    fontSize: "15px",
    color: "#475569",
    fontWeight: "600"
  },
  cardValue: {
    marginTop: "12px",
    marginBottom: 0,
    fontSize: "30px",
    fontWeight: "700",
    color: "#0f172a"
  },
  filtersContainer: {
    display: "grid",
    gridTemplateColumns: "2fr 1fr 1fr",
    gap: "12px",
    marginBottom: "18px"
  },
  filterInput: {
    width: "100%",
    padding: "12px 14px",
    borderRadius: "10px",
    border: "1px solid #cbd5e1",
    backgroundColor: "#ffffff",
    fontSize: "14px",
    outline: "none",
    boxSizing: "border-box"
  },
  filterSelect: {
    width: "100%",
    padding: "12px 14px",
    borderRadius: "10px",
    border: "1px solid #cbd5e1",
    backgroundColor: "#ffffff",
    fontSize: "14px",
    outline: "none",
    boxSizing: "border-box"
  },
  tableContainer: {
    backgroundColor: "#ffffff",
    padding: "22px",
    borderRadius: "18px",
    boxShadow: "0 8px 24px rgba(15, 23, 42, 0.06)",
    border: "1px solid #e2e8f0"
  },
  sectionTitle: {
    marginTop: 0,
    marginBottom: "18px",
    fontSize: "22px",
    color: "#0f172a"
  },
  emptyText: {
    color: "#64748b"
  },
  table: {
    width: "100%",
    borderCollapse: "collapse",
    overflow: "hidden"
  },
  tableHeadRow: {
    backgroundColor: "#0f172a"
  },
  thStyle: {
    padding: "14px",
    textAlign: "left",
    color: "#ffffff",
    fontWeight: "600",
    fontSize: "14px"
  },
  tdStyle: {
    padding: "14px",
    borderBottom: "1px solid #e2e8f0",
    color: "#334155",
    fontSize: "14px",
    verticalAlign: "middle"
  },
  rowEven: {
    backgroundColor: "#ffffff"
  },
  rowOdd: {
    backgroundColor: "#f8fafc"
  },
  actionButtons: {
    display: "flex",
    gap: "8px",
    flexWrap: "wrap"
  },
  editButton: {
    padding: "8px 12px",
    border: "none",
    borderRadius: "8px",
    backgroundColor: "#2563eb",
    color: "#ffffff",
    cursor: "pointer",
    fontWeight: "600"
  },
  deleteButton: {
    padding: "8px 12px",
    border: "none",
    borderRadius: "8px",
    backgroundColor: "#dc2626",
    color: "#ffffff",
    cursor: "pointer",
    fontWeight: "600"
  }
};

export default Dashboard;