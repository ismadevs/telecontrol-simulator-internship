import { useState } from 'react';
import { Pencil, Trash2, ChevronRight, ChevronDown } from 'lucide-react';

const NodoEnte = ({
  ente,
  livello = 0,
  enteAttivoId,
  entiConVariabiliAttive = [],
  onClickEnte,
  apriModaleModifica,
  apriModaleElimina,
}) => {
  const [isExpanded, setIsExpanded] = useState(false);
  const hasChildren = ente.children && ente.children.length > 0;

  const nomeBreve = ente.displayName
    ? ente.displayName.split('\\').pop()
    : (ente.nome || ente.name);

  // Evidenziato (sfondo scuro) se è l'ente attivo nel pannello variabili
  const isAttivo = enteAttivoId === ente.id;
  // Bordo verde se ha variabili selezionate
  const haVariabiliAttive = entiConVariabiliAttive.includes(ente.id);

  return (
    <div className="nodo-container">
      <div
        className={`enti__item nodo-row ${isAttivo ? "active selected" : ""}`}
        onClick={() => onClickEnte(ente)}
        style={{
          marginLeft: livello > 0 ? '4px' : '0',
          outline: haVariabiliAttive ? '2px solid #0ade4d' : 'none',
          borderRadius: '8px',
        }}
      >
        <div className="ente-row-top" style={{ paddingLeft: `${livello * 16}px` }}>
          <div
            className="nodo-icon-wrapper"
            onClick={(e) => {
              e.stopPropagation();
              if (hasChildren) setIsExpanded(!isExpanded);
            }}
          >
            {hasChildren ? (
              isExpanded ? <ChevronDown size={18} /> : <ChevronRight size={18} />
            ) : (
              <span className="nodo-placeholder" />
            )}
          </div>
          <span className="ente-name">{nomeBreve}</span>
        </div>

        <div className="ente-row-bottom" style={{ paddingLeft: `${(livello * 16) + 24}px` }}>
          <span className="template-tag">
            {ente.templateName || "Nessun Template"}
          </span>
          <div className="ente-actions">
            <button
              className="btn-edit-ente"
              onClick={(e) => { e.stopPropagation(); apriModaleModifica(ente); }}
              title="Modifica ente"
            >
              <Pencil size={18} strokeWidth={2.5} />
            </button>
            <button
              className="btn-delete-ente"
              onClick={(e) => { e.stopPropagation(); apriModaleElimina(ente); }}
              title="Elimina ente"
            >
              <Trash2 size={18} strokeWidth={2.5} />
            </button>
          </div>
        </div>
      </div>

      {hasChildren && isExpanded && (
        <div className="nodo-children-thread">
          {ente.children.map(figlio => (
            <NodoEnte
              key={figlio.id}
              ente={figlio}
              livello={livello + 1}
              enteAttivoId={enteAttivoId}
              entiConVariabiliAttive={entiConVariabiliAttive}
              onClickEnte={onClickEnte}
              apriModaleModifica={apriModaleModifica}
              apriModaleElimina={apriModaleElimina}
            />
          ))}
        </div>
      )}
    </div>
  );
};

export default function AlberoEnti({
  entiPiatti,
  enteAttivoId,
  entiConVariabiliAttive = [],
  onClickEnte,
  apriModaleModifica,
  apriModaleElimina,
}) {
  const costruisciAlbero = (flatList) => {
    const tree = [];
    const lookup = {};
    flatList.forEach(item => { lookup[item.id] = { ...item, children: [] }; });
    flatList.forEach(item => {
      if (item.parentId && lookup[item.parentId]) {
        lookup[item.parentId].children.push(lookup[item.id]);
      } else {
        tree.push(lookup[item.id]);
      }
    });
    return tree;
  };

  const alberoStrutturato = costruisciAlbero(entiPiatti);

  return (
    <div className="enti__list_tree">
      {alberoStrutturato.map(enteRadice => (
        <NodoEnte
          key={enteRadice.id}
          ente={enteRadice}
          enteAttivoId={enteAttivoId}
          entiConVariabiliAttive={entiConVariabiliAttive}
          onClickEnte={onClickEnte}
          apriModaleModifica={apriModaleModifica}
          apriModaleElimina={apriModaleElimina}
        />
      ))}
    </div>
  );
}