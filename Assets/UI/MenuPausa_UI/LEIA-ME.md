# Menu de pausa (lateral) – assets para a Unity

Peças do menu de pausa dividido ao meio: lista de opções à esquerda e informação à direita.
Feito para um **Canvas de 1920×1080**. `_referencia_montada_1920x1080.png` é o menu reconstruído só com estas peças; usem-no como guia.

## Importar
Seleciona todos os PNG → Texture Type **Sprite (2D and UI)** · Compression **None** · Filter Mode **Bilinear** (a UI não é pixel art) → Apply.
Nos ficheiros com `9slice` no nome: Sprite Editor → arrastar as linhas verdes para a **Border** indicada abaixo → Apply; no componente Image usar **Image Type: Sliced**.

## Peças
| Pasta / ficheiro | Para quê | Notas |
|---|---|---|
| Fundo/escurecer_fundo_4x4 | escurece o jogo por trás | Image a ocupar o ecrã todo (stretch) |
| Fundo/linhas_scan_tile_4x4 | linhas horizontais estilo CRT | Image Type **Tiled**, ecrã todo |
| Paineis/painel_lateral_645x1080 | coluna da esquerda com a linha magenta | âncora: esquerda, altura total |
| Paineis/cartao_info_9slice_64x64 | cartões da direita | **Sliced**, Border 8 px |
| Paineis/painel_neon_ciano_9slice_96x96 | painel extra (ex.: submenu Opções) | **Sliced**, Border 24 px |
| Titulo/titulo_PAUSA | título com brilho magenta | ou usar TextMeshPro + Glow |
| Botoes/botao_normal / selecionado / pressionado | fundo de cada opção | no Button: Transition **Sprite Swap** (Highlighted/Selected = selecionado, Pressed = pressionado) |
| Botoes/seta_selecao | triângulo ao lado da opção selecionada | ativar só no botão selecionado |
| Icones/icone_objeto_portal, icone_segredo, icone_tempo | cartão de progresso | |
| Icones/icone_habilidade_salto_duplo / dash / bloqueada | cartão de habilidades | trocar o sprite quando a habilidade é desbloqueada |
| Icones/indicador_checkpoint | ponto verde no cartão de explicação | |
| Teclas/tecla_moldura_9slice_48x48 | moldura das teclas no rodapé | **Sliced**, Border 10 px |

Os textos não estão em imagem: usar **TextMeshPro** para poder traduzir e alterar valores (2/4, tempo, etc.).

## Posições (Canvas 1920×1080, origem no canto superior esquerdo)
| Elemento | Posição (x, y) | Tamanho |
|---|---|---|
| painel_lateral | 0, 0 | 645 × 1080 |
| titulo_PAUSA | 40, 72 | 306 × 120 |
| botões (5) | 60, 255 → espaçamento 84 px | 525 × 75 |
| texto dos botões | +75 px à direita da borda do botão | TMP 33 pt, branco (selecionado) / #9AA3C7 (normal) |
| cartão "Progresso da área" | 870, 105 | 960 × 225 |
| cartão "Habilidades" | 870, 360 | 960 × 195 |
| cartão "Explicação" | 870, 585 | 960 × 165 |
| rodapé com teclas | centrado na metade direita, y = 1002 | moldura 39 px de altura |

## Cores
Ciano #00E5FF · magenta #D63AD6 · amarelo #FFD23F · verde #43D17A · texto #E8ECFF · texto secundário #7F88B0 / #9AA3C7 · fundo dos painéis #080A18.

## Fonte sugerida
Uma fonte mono (ex.: **JetBrains Mono** ou **Share Tech Mono**, ambas gratuitas) convertida para TextMeshPro em Window → TextMeshPro → Font Asset Creator.
