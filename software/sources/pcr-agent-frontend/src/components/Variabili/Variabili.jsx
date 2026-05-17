import { SlidersHorizontal, Loader2, X, Trash2, Square } from "lucide-react";
import { useState, useEffect } from "react";
import "./Variabili.css";
import ModaleSimulazione from "./ModaleSimulazione";

function Variabili({
  onShowSnackbar,
  enteAttivo,
  varIdsSelezionati = [],
  onChangeSelezione,
  selezioniPerEnte = {},
  variabiliPerEnte = {},
  onVariabiliCaricate,
}) {
  const [activeTab, setActiveTab] = useState("allarmi");
  const [variabili, setVariabili] = useState([]);
  const [isLoading, setIsLoading] = useState(false);

  const [isModaleAggiungiOpen, setIsModaleAggiungiOpen] = useState(false);
  const [nuovoNome, setNuovoNome] = useState("");
  const [nuovaDescrizione, setNuovaDescrizione] = useState("");
  const [nuovoLivello, setNuovoLivello] = useState("2");
  const [nuovoTipo, setNuovoTipo] = useState("boolean");
  const [isModaleEliminaOpen, setIsModaleEliminaOpen] = useState(false);
  const [variabileDaEliminare, setVariabileDaEliminare] = useState(null);
  const [isModaleInviaOpen, setIsModaleInviaOpen] = useState(false);
  const [isSimulazioneInCorso, setIsSimulazioneInCorso] = useState(false);

  const selectedTemplate = enteAttivo?.templateName || "";

  useEffect(() => {
    setVariabili([]);
    if (!enteAttivo?.id || !selectedTemplate) return;

    // Se abbiamo già caricato le variabili per questo ente vengono riusate
    if (variabiliPerEnte[enteAttivo.id]) {
      setVariabili(variabiliPerEnte[enteAttivo.id]);
      return;
    }

    setIsLoading(true);
    fetch(`http://localhost:5096/api/Variabili/template/${selectedTemplate}`)
      .then(r => r.ok ? r.json() : [])
      .then(data => {
        const dataConNome = data.map(v => ({
          ...v,
          nomeEnte: enteAttivo.nome || enteAttivo.name || `Ente ${enteAttivo.id}`,
          apparatoId: enteAttivo.apparatoId || enteAttivo.id,
        }));
        setVariabili(dataConNome);
        onVariabiliCaricate(enteAttivo.id, dataConNome);
      })
      .catch(() => setVariabili([]))
      .finally(() => setIsLoading(false));

  }, [enteAttivo?.id]);

  // ─── GESTORI ──────────────────────────────────────────────────────────────

  const toggleSelezione = (id) => {
    const nuovi = varIdsSelezionati.includes(id)
      ? varIdsSelezionati.filter(vId => vId !== id)
      : [...varIdsSelezionati, id];
    onChangeSelezione(nuovi);
  };

  const gestisciCambioLivello = (e) => {
    const livelloScelto = e.target.value;
    setNuovoLivello(livelloScelto);
    if (livelloScelto === "2") setNuovoTipo("boolean");
    else setNuovoTipo("");
  };

  const gestoreSalvataggio = async () => {
    if (!nuovoNome.trim() || !nuovaDescrizione.trim()) {
      onShowSnackbar("Il Codice e la Descrizione sono obbligatori!", "errore");
      return;
    }
    const payload = {
      kName: nuovoNome.trim(),
      kDescription: nuovaDescrizione.trim(),
      level: nuovoLivello,
      type: nuovoTipo.trim(),
      deviceType: selectedTemplate
    };
    try {
      const response = await fetch("http://localhost:5096/api/Variabili", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(payload),
      });
      if (response.ok) {
        onShowSnackbar("Variabile aggiunta", "successo");
        setIsModaleAggiungiOpen(false);
        setNuovoNome("");
        setNuovaDescrizione("");
        setNuovoLivello("2");
        setNuovoTipo("boolean");
        fetch(`http://localhost:5096/api/Variabili/template/${selectedTemplate}`)
          .then(r => r.ok ? r.json() : [])
          .then(data => {
            const dataConNome = data.map(v => ({
              ...v,
              nomeEnte: enteAttivo.nome || enteAttivo.name || `Ente ${enteAttivo.id}`,
              apparatoId: enteAttivo.apparatoId || enteAttivo.id,
            }));
            setVariabili(dataConNome);
            onVariabiliCaricate(enteAttivo.id, dataConNome);
          })
      } else {
        const err = await response.json();
        onShowSnackbar(err.messaggio || "Errore salvataggio", "errore");
      }
    } catch { onShowSnackbar("Errore connessione", "errore"); }
  };

  const apriModaleElimina = (e, variabile) => {
    e.stopPropagation();
    setVariabileDaEliminare(variabile);
    setIsModaleEliminaOpen(true);
  };

  const gestoreConfermaEliminazione = async () => {
    if (!variabileDaEliminare) return;
    try {
      const response = await fetch(
        `http://localhost:5096/api/Variabili/${variabileDaEliminare.id}`,
        { method: "DELETE" }
      );
      if (response.ok) {
        onShowSnackbar("Variabile eliminata", "successo");
        onChangeSelezione(varIdsSelezionati.filter(id => id !== variabileDaEliminare.id));
        const nuoveVariabili = variabili.filter(v => v.id !== variabileDaEliminare.id);
        setVariabili(nuoveVariabili);
        onVariabiliCaricate(enteAttivo.id, nuoveVariabili);
        setIsModaleEliminaOpen(false);
        setVariabileDaEliminare(null);
      }
    } catch { onShowSnackbar("Errore connessione", "errore"); }
  };

  // Costruisce le variabili selezionate per tutti gli enti (non solo quello attivo)
  // usando variabiliPerEnte che contiene le variabili di ogni ente visitato
  const oggettiVariabiliSelezionate = Object.entries(selezioniPerEnte).flatMap(([enteIdStr, varIds]) => {
  if (varIds.length === 0) return [];
  const enteId = Number(enteIdStr); 
  const varDelEnte = variabiliPerEnte[enteId] || [];
  return varDelEnte
    .filter(v => varIds.includes(v.id))
    .map(v => ({
      ...v,
      id: `${enteId}_${v.id}`,
      nomeEnte: v.nomeEnte || `Ente ${enteId}`,
      apparatoId: Number(v.apparatoId) || enteId, 
      enteId: enteId,                              
    }));
  });

  const avviaSimulazione = async (variabiliPayload) => {
    if (!enteAttivo && Object.keys(selezioniPerEnte).length === 0) {
      onShowSnackbar("Seleziona almeno un Ente!", "errore");
      return;
    }
    const isContinuo = variabiliPayload.some(v => v.inviaRipetutamente || v.ondaQuadra);

    const gruppiPerApparato = {};
    variabiliPayload.forEach(v => {
      const apparatoId = Number(v.apparatoId);
      const enteId = Number(v.enteId);
      if (!gruppiPerApparato[apparatoId]) {
        gruppiPerApparato[apparatoId] = { apparatoId, variabili: [] };
      }
      gruppiPerApparato[apparatoId].variabili.push({
        ...v,
        variabileId: enteId,
        apparatoId,
      });
    });

    try {
      // Prima stoppa eventuali simulazioni già attive per questi apparati
      await Promise.allSettled(
        Object.keys(gruppiPerApparato).map(apparatoId =>
          fetch(`http://localhost:5096/api/Simulazione/stop/${apparatoId}`, { method: 'POST' })
        )
      );

      // Piccola pausa per dare tempo al backend di pulire
      await new Promise(resolve => setTimeout(resolve, 300));

      // Poi avvia
      const results = await Promise.all(
        Object.values(gruppiPerApparato).map(async gruppo => {
          const res = await fetch('http://localhost:5096/api/Simulazione/start', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
              apparatoId: gruppo.apparatoId,
              variabili: gruppo.variabili
            })
          });
          if (!res.ok) {
            const errBody = await res.json().catch(() => ({}));
            console.error(`Errore apparato ${gruppo.apparatoId}:`, errBody);
          }
          return res;
        })
      );

      if (results.every(r => r.ok)) {
        setIsModaleInviaOpen(false);
        if (isContinuo) {
          setIsSimulazioneInCorso(true);
          onShowSnackbar("Simulazione continua avviata in background!", "successo");
        } else {
          setIsSimulazioneInCorso(false);
          onShowSnackbar("Variabili inviate con successo!", "successo");
          onChangeSelezione([]);
        }
      } else {
        onShowSnackbar("Errore durante l'invio di alcune variabili.", "errore");
      }
    } catch {
      onShowSnackbar("Errore imprevisto o di rete.", "errore");
    }
  };

  const fermaSimulazione = async () => {
    try {
      // Raccoglie gli apparatoId unici da tutte le selezioni attive
      const apparatoIds = new Set(
        Object.keys(selezioniPerEnte)
          .filter(enteId => (selezioniPerEnte[enteId] || []).length > 0)
          .map(enteId => {
            const vars = variabiliPerEnte[Number(enteId)] || [];
            return vars[0]?.apparatoId;
          })
          .filter(Boolean)
          .map(Number)
      );

      // usa l'ente attivo
      if (apparatoIds.size === 0 && enteAttivo) {
        apparatoIds.add(Number(enteAttivo.apparatoId || enteAttivo.id));
      }

      await Promise.all(
        [...apparatoIds].map(apparatoId =>
          fetch(`http://localhost:5096/api/Simulazione/stop/${apparatoId}`, { method: 'POST' })
        )
      );

      setIsSimulazioneInCorso(false);
      onShowSnackbar("Trasferimento variabili fermato con successo.", "successo");
    } catch {
      onShowSnackbar("Errore durante l'interruzione", "errore");
    }
  };

  // ─── RENDER PRE-CALCOLATO ─────────────────────────────────────────────────

  const variabiliFiltrate = variabili.filter((v) => {
    if (activeTab === "allarmi") return String(v.level) === "2";
    if (activeTab === "misure") return String(v.level) === "3";
    return true;
  });

  const totaleVariabiliDaInviare = Object.values(selezioniPerEnte)
    .reduce((acc, ids) => acc + ids.length, 0);

  const entiConSelezioni = Object.values(selezioniPerEnte)
    .filter(ids => ids.length > 0).length;

  const headerTitle = !enteAttivo
    ? "Gestione Variabili"
    : `Variabili: ${selectedTemplate} · ${enteAttivo.nome || enteAttivo.name}`;

  // ─── RENDER ───────────────────────────────────────────────────────────────

  return (
    <div className="variabili-panel">

      <div className="panel__header">
        <SlidersHorizontal size={18} />
        <h2>{headerTitle}</h2>
      </div>
 
      {/* CONTROLLI TAB */}
      <div className="variabili__controls">
        <div className="variabili__tabs">
          <button
            className={`variabili__tab-btn ${activeTab === "allarmi" ? "active" : ""}`}
            onClick={() => setActiveTab("allarmi")}
          >
            Allarmi
          </button>
          <button
            className={`variabili__tab-btn ${activeTab === "misure" ? "active" : ""}`}
            onClick={() => setActiveTab("misure")}
          >
            Misure
          </button>
        </div>
      </div>

      <ul className="variabili__list">
        {isLoading ? (
          <div className="loading-state" style={{ display: "flex", flexDirection: "column", alignItems: "center", justifyContent: "center", height: "100%" }}>
            <Loader2 className="animate-spin" size={24} color="#666" />
          </div>
        ) : !selectedTemplate ? (
          <p className="empty-filter">Seleziona un ente per vedere le variabili</p>
        ) : variabiliFiltrate.length > 0 ? (
          variabiliFiltrate.map((v) => (
            <li
              key={v.id}
              className={`variabili__item ${varIdsSelezionati.includes(v.id) ? "selected" : ""}`}
              onClick={() => !isSimulazioneInCorso && toggleSelezione(v.id)}
              style={{
                opacity: isSimulazioneInCorso && !varIdsSelezionati.includes(v.id) ? 0.5 : 1,
                cursor: isSimulazioneInCorso ? 'default' : 'pointer'
              }}
            >
              <div className="var-row-top">
                <span className="var-name">{v.kName}</span>
              </div>
              <div className="var-row-bottom">
                <div className="var-tags">
                  <span className="level-tag">Livello {v.level}</span>
                  <span className="type-tag">{v.type}</span>
                </div>
                <div className="var-actions">
                  <button
                    className="btn-delete-var"
                    disabled={isSimulazioneInCorso}
                    onClick={(e) => apriModaleElimina(e, v)}
                  >
                    <Trash2 size={18} strokeWidth={2.5} />
                  </button>
                </div>
              </div>
            </li>
          ))
        ) : (
          <p className="empty-filter">Nessuna variabile trovata per {activeTab}</p>
        )}
      </ul>

      <div className="variabili__bottom" style={{ display: 'flex', gap: '10px' }}>
        {isSimulazioneInCorso ? (
          <button
            className="btn-variabili-primary"
            style={{ backgroundColor: '#fe2f55', flex: 1 }}
            onClick={fermaSimulazione}
          >
            <Square size={16} style={{ marginRight: '8px' }} /> Ferma Trasferimento
          </button>
        ) : (
          <button
            className="btn-variabili-primary"
            style={{
              backgroundColor: totaleVariabiliDaInviare > 0 ? '#0ade4d' : '#a0a0a0',
              flex: 1,
              cursor: totaleVariabiliDaInviare > 0 ? 'pointer' : 'not-allowed'
            }}
            disabled={totaleVariabiliDaInviare === 0}
            onClick={() => setIsModaleInviaOpen(true)}
          >
            Invia {totaleVariabiliDaInviare} {totaleVariabiliDaInviare === 1 ? "Variabile" : "Variabili"}
            {entiConSelezioni > 1 ? ` (${entiConSelezioni} enti)` : ""}
          </button>
        )}

        <button
          className="btn-variabili-primary"
          disabled={!selectedTemplate || isSimulazioneInCorso}
          style={{ opacity: (!selectedTemplate || isSimulazioneInCorso) ? 0.5 : 1, flex: 1 }}
          onClick={() => setIsModaleAggiungiOpen(true)}
        >
          Aggiungi Variabile
        </button>
      </div>

      <ModaleSimulazione
        isOpen={isModaleInviaOpen}
        onClose={() => setIsModaleInviaOpen(false)}
        variabiliSelezionate={oggettiVariabiliSelezionate}
        onAvvia={avviaSimulazione}
      />

      {isModaleAggiungiOpen && (
        <div className="modale-overlay">
          <div className="modale-box">
            <div className="modale-header">
              <h3>Nuova Variabile</h3>
              <button className="btn-close" onClick={() => setIsModaleAggiungiOpen(false)}>
                <X size={20} />
              </button>
            </div>
            <div className="modale-body">
              <div className="input-group">
                <label>Nome Variabile (KName)</label>
                <input type="text" value={nuovoNome} onChange={(e) => setNuovoNome(e.target.value)} placeholder="Es. Pressione_1" />
              </div>
              <div className="input-group">
                <label>Descrizione</label>
                <input type="text" value={nuovaDescrizione} onChange={(e) => setNuovaDescrizione(e.target.value)} placeholder="Es. Temperatura" />
              </div>
              <div className="input-group">
                <label>Livello</label>
                <select value={nuovoLivello} onChange={gestisciCambioLivello}>
                  <option value="2">Livello 2 (Allarme)</option>
                  <option value="3">Livello 3 (Misura)</option>
                </select>
              </div>
              {nuovoLivello === "2" ? (
                <div className="input-group">
                  <label>Tipo di Variabile</label>
                  <input type="text" value="boolean" disabled style={{ backgroundColor: "#f5f5f5" }} />
                </div>
              ) : (
                <div className="input-group">
                  <label>Tipo / Unità di Misura</label>
                  <input type="text" value={nuovoTipo} onChange={(e) => setNuovoTipo(e.target.value)} placeholder="Es. numeric" />
                </div>
              )}
            </div>
            <div className="modale-footer">
              <button className="btn-secondary" onClick={() => setIsModaleAggiungiOpen(false)}>Annulla</button>
              <button className="btn-primary" onClick={gestoreSalvataggio}>Conferma</button>
            </div>
          </div>
        </div>
      )}

      {isModaleEliminaOpen && variabileDaEliminare && (
        <div className="modale-overlay">
          <div className="modale-box">
            <div className="modale-header">
              <h3>Conferma Eliminazione</h3>
              <button className="btn-close" onClick={() => setIsModaleEliminaOpen(false)}>
                <X size={20} />
              </button>
            </div>
            <div className="modale-body">
              <p style={{ margin: 0, lineHeight: "1.5" }}>
                Eliminare la variabile <strong>{variabileDaEliminare.kDescription}</strong>?
              </p>
            </div>
            <div className="modale-footer">
              <button className="btn-secondary" onClick={() => setIsModaleEliminaOpen(false)}>Annulla</button>
              <button
                className="btn-primary"
                style={{ backgroundColor: "#ff4d4f", borderColor: "#ff4d4f" }}
                onClick={gestoreConfermaEliminazione}
              >
                Elimina
              </button>
            </div>
          </div>
        </div>
      )}

    </div>
  );
}

export default Variabili;