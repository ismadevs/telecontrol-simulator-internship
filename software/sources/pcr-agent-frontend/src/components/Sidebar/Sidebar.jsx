import { useState, useEffect } from 'react';
import { Cpu, X, Pencil, Trash2, Info } from 'lucide-react';
import './Sidebar.css';

function Sidebar({ onShowSnackbar, onSelectApparato, selectedId }) {

  // ── STATI LOCALI ────────────────────────────────────────────────
  const [apparati, setApparati] = useState([]);
  const [search, setSearch] = useState('');
  const [error, setError] = useState(null);

  // Stati modale aggiunta
  const [isFinestraOpen, setIsFinestraOpen] = useState(false);
  const [nuovoNome, setNuovoNome] = useState('');
  const [nuovaTipologia, setNuovaTipologia] = useState('HMR9');

  // Stati modale modifica ed elimina (conservati per uso futuro)
  const [isModaleModificaOpen, setIsModaleModificaOpen] = useState(false);
  const [apparatoInModifica, setApparatoInModifica] = useState(null);
  const [isModaleEliminaOpen, setIsModaleEliminaOpen] = useState(false);
  const [apparatoDaEliminare, setApparatoDaEliminare] = useState(null);

  // Per la modale informazioni
  const [isModaleInfoOpen, setIsModaleInfoOpen] = useState(false);
  const [apparatoInfo, setApparatoInfo] = useState(null);


  // ── RICERCA SERVER-SIDE CON DEBOUNCE ────────────────────────────
  // Aspetta 500ms dall'ultima lettera digitata prima di chiamare il server
  useEffect(() => {
    const caricaDati = async () => {
      try {
        const url = search
          ? `http://localhost:5096/api/apparati?search=${encodeURIComponent(search)}`
          : 'http://localhost:5096/api/apparati';

        const res = await fetch(url);
        if (!res.ok) throw new Error('Errore nel caricamento dal server');
        const data = await res.json();
        setApparati(data);
        setError(null);
      } catch (err) {
        setError(err.message);
      }
    };

    const timer = setTimeout(() => caricaDati(), 500);
    return () => clearTimeout(timer);
  }, [search]);


  // ── GESTORI (alcuni stub per uso futuro) ───────────────────────────────
  
  const gestoreConferma = async () => {
    // Validazione "preventiva" lato client (risparmia una chiamata al server)
    if (!nuovoNome.trim()) {
      onShowSnackbar("Inserisci un nome prima di confermare", "errore");
      return;
    }

    try {
      const response = await fetch("http://localhost:5096/api/apparati", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ Nome: nuovoNome, Tipo: nuovaTipologia }),
      });

      const data = await response.json();

      if (response.ok) {
        setApparati((prev) => [...prev, data]);
        onShowSnackbar("Apparato aggiunto!", "successo");
        setIsFinestraOpen(false);
        setNuovoNome("");
      } else {
        // Qui mostriamo il messaggio esatto che arriva dal C# (es. "Esiste già...")
        onShowSnackbar(data.messaggio || "Errore durante l'aggiunta", "errore");
      }
    } catch (err) {
      onShowSnackbar("Server non raggiungibile", "errore");
    }
  };

  const gestoreModifica = () => {
    console.log('[Sidebar] gestoreModifica: modifica non ancora implementata su DB', apparatoInModifica);
    setIsModaleModificaOpen(false);
  };

  const gestoreElimina = () => {
    console.log('[Sidebar] gestoreElimina: eliminazione non ancora implementata su DB', apparatoDaEliminare);
    setIsModaleEliminaOpen(false);
  };


  return (
    <aside className="sidebar">
      {/* ── PARTE ALTA (Fissa) ── */}
      <div className="sidebar__top">
        <div className="panel__header">
          <Cpu size={18} />
          <h2>Apparati</h2>
          <span> - </span>
          {/* Badge con il numero totale di apparati */}
          {!error && apparati.length > 0 && (
            <span className="apparati-count">
              {apparati.length.toLocaleString()}
            </span>
          )}
        </div>
        <input
          className="sidebar__search"
          type="text"
          placeholder="Cerca apparato..."
          value={search}
          onChange={(e) => setSearch(e.target.value)}
        />
      </div>

      {/* ── PARTE CENTRALE (Feed Scrollabile) ── */}
      <ul className="sidebar__list">
        {error && <p className="sidebar__error">{error}</p>}
        {!error && apparati.length === 0 && (
          <p className="sidebar__empty">Nessun apparato trovato</p>
        )}

        {apparati.map((apparato) => (
          <li
            key={apparato.id}
            className={`sidebar__item ${selectedId === apparato.id ? "sidebar__item--active" : ""}`}
            onClick={() =>
              onSelectApparato(selectedId === apparato.id ? null : apparato)
            }
            // LA MAGIA È QUI: Usiamo \n per mandare a capo il testo nel tooltip nativo
            title={`Nome: ${apparato.nome}\nTipologia: ${apparato.tipo}\nID: ${apparato.id}`}
          >
            <span className="sidebar__item-name">{apparato.displayName}</span>

            {/* NUOVO BOTTONE INFO */}
            <div className="apparato-actions">
              <button
                className="btn-info-apparato"
                title="Dettagli apparato"
                onClick={(e) => {
                  e.stopPropagation(); // Evita di selezionare l'apparato
                  setApparatoInfo(apparato);
                  setIsModaleInfoOpen(true);
                }}
              >
                <Info size={16} strokeWidth={2.5} />
              </button>
            </div>

            {/* Bottoni modifica/elimina — nascosti via CSS, conservati per uso futuro */}
            <div className="apparato-actions apparato-actions--hidden">
              <button
                className="btn-edit-apparato"
                title="Modifica apparato"
                onClick={(e) => {
                  e.stopPropagation();
                  setApparatoInModifica(apparato);
                  setNuovoNome(apparato.nome);
                  setNuovaTipologia(apparato.tipo || "HMR9");
                  setIsModaleModificaOpen(true);
                }}
              >
                <Pencil size={15} strokeWidth={2.5} />
              </button>

              <button
                className="btn-delete-apparato"
                title="Elimina apparato"
                onClick={(e) => {
                  e.stopPropagation();
                  setApparatoDaEliminare(apparato);
                  setIsModaleEliminaOpen(true);
                }}
              >
                <Trash2 size={15} strokeWidth={2.5} />
              </button>
            </div>
          </li>
        ))}
      </ul>

      {/* ── PARTE BASSA (Fissa: Tasto Aggiungi) ── */}
      <div className="sidebar__bottom">
        <button
          className="btn-aggiungi"
          onClick={() => setIsFinestraOpen(true)}
        >
          <span>Aggiungi Apparato</span>
        </button>
      </div>

      {/* ── MODALE AGGIUNGI ── */}
      {isFinestraOpen && (
        <div className="modale-overlay">
          <div className="modale-box">
            <div className="modale-header">
              <h3>Nuovo Apparato</h3>
              <button
                className="btn-close"
                onClick={() => setIsFinestraOpen(false)}
              >
                <X size={20} />
              </button>
            </div>
            <div className="modale-body">
              <div className="input-group">
                <label>Nome identificativo</label>
                <input
                  type="text"
                  value={nuovoNome}
                  onChange={(e) => setNuovoNome(e.target.value)}
                  onKeyDown={(e) => e.key === "Enter" && gestoreConferma()}
                  placeholder="Es. Stazione Centrale"
                  autoFocus
                />
              </div>
              <div className="input-group">
                <label>Tipologia</label>
                <select
                  value={nuovaTipologia}
                  onChange={(e) => setNuovaTipologia(e.target.value)}
                >
                  <option value="HMR9">HMR9</option>
                  <option value="SIAP">SIAP</option>
                  <option value="RTB">RTB</option>
                </select>
              </div>
            </div>
            <div className="modale-footer">
              <button
                className="btn-secondary"
                onClick={() => setIsFinestraOpen(false)}
              >
                Annulla
              </button>
              <button className="btn-primary" onClick={gestoreConferma}>
                Conferma
              </button>
            </div>
          </div>
        </div>
      )}

      {/* ── MODALE MODIFICA (conservata per uso futuro) ── */}
      {isModaleModificaOpen && (
        <div className="modale-overlay">
          <div className="modale-box">
            <div className="modale-header">
              <h3>Modifica: {apparatoInModifica?.displayName}</h3>
              <button
                className="btn-close"
                onClick={() => setIsModaleModificaOpen(false)}
              >
                <X size={20} />
              </button>
            </div>
            <div className="modale-body">
              <div className="input-group">
                <label>Nuovo Nome identificativo</label>
                <input
                  type="text"
                  value={nuovoNome}
                  onChange={(e) => setNuovoNome(e.target.value)}
                  placeholder="Es. Stazione Nord"
                />
              </div>
              <div className="input-group">
                <label>Tipologia</label>
                <select
                  value={nuovaTipologia}
                  onChange={(e) => setNuovaTipologia(e.target.value)}
                >
                  <option value="HMR9">HMR9</option>
                  <option value="SIAP">SIAP</option>
                  <option value="RTB">RTB</option>
                </select>
              </div>
            </div>
            <div className="modale-footer">
              <button
                className="btn-secondary"
                onClick={() => setIsModaleModificaOpen(false)}
              >
                Annulla
              </button>
              <button className="btn-primary" onClick={gestoreModifica}>
                Salva Modifiche
              </button>
            </div>
          </div>
        </div>
      )}

      {/* ── MODALE ELIMINA (conservata per uso futuro) ── */}
      {isModaleEliminaOpen && (
        <div className="modale-overlay">
          <div className="modale-box">
            <div className="modale-header">
              <h3>Conferma Eliminazione</h3>
            </div>
            <div className="modale-body">
              <p>
                Sei sicuro di voler eliminare{" "}
                <b>{apparatoDaEliminare?.displayName}</b>?
              </p>
            </div>
            <div className="modale-footer">
              <button
                className="btn-secondary"
                onClick={() => setIsModaleEliminaOpen(false)}
              >
                Annulla
              </button>
              <button
                className="btn-primary"
                style={{ backgroundColor: "#ff4d4f", borderColor: "#ff4d4f" }}
                onClick={gestoreElimina}
              >
                Conferma
              </button>
            </div>
          </div>
        </div>
      )}

      {/* ── NUOVA MODALE INFORMAZIONI ── */}
      {isModaleInfoOpen && apparatoInfo && (
        <div className="modale-overlay">
          <div className="modale-box modale-box--info">
            <div className="modale-header">
              <div
                style={{ display: "flex", alignItems: "center", gap: "10px" }}
              >
                <Info size={20} color="#1a1a1a" />
                <h3>Dettagli Apparato</h3>
              </div>
              <button
                className="btn-close"
                onClick={() => setIsModaleInfoOpen(false)}
              >
                <X size={20} />
              </button>
            </div>

            <div className="modale-body">
              <div className="info-row">
                <label>Nome Completo</label>
                <span>{apparatoInfo.nome}</span>
              </div>

              <div className="info-row">
                <label>Tipologia Tecnologica</label>
                <span className="badge-tipo">{apparatoInfo.tipo}</span>
              </div>

              <div className="info-row">
                <label>Identificativo Sistema</label>
                <span>{apparatoInfo.id}</span>
              </div>
            </div>

            <div className="modale-footer">
              <button
                className="btn-primary"
                onClick={() => setIsModaleInfoOpen(false)}
              >
                Chiudi
              </button>
            </div>
          </div>
        </div>
      )}
    </aside>
  );
}

export default Sidebar;