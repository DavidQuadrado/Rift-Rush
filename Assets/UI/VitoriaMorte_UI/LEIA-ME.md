# Ecrãs de Vitória e de Morte – assets para a Unity

Mesmo estilo do menu de pausa. Feito para um **Canvas de 1920×1080**.
`_referencia_vitoria_1920x1080.png` e `_referencia_morte_1920x1080.png` mostram os ecrãs montados só com estas peças.
Os ícones de objetos, segredos e tempo e as camadas de escurecer/linhas vêm do pacote **MenuPausa_UI**.

## Importar
Texture Type **Sprite (2D and UI)** · Compression **None** · Filter Mode **Bilinear**.
Ficheiros `9slice`: Sprite Editor → Border **24 px** → Image Type **Sliced**.
Botões: componente Button com Transition **Sprite Swap** (normal → selecionado → pressionado).
Textos (valores, mensagens, nomes dos botões) em **TextMeshPro**.

## Vitória (pasta Vitoria/)
| Ficheiro | Uso |
|---|---|
| fundo_raios_luz_1920x1080 | raios ciano atrás do painel (pode rodar devagar: Z +5°/s) |
| emblema_portal_ativo_240 | portal triangular por cima do painel |
| titulo_VITORIA / subtitulo_NIVEL_CONCLUIDO | títulos com brilho |
| classificacao_triangulo_cheia / vazia | classificação de 0 a 3 (ex.: objetos, segredos, tempo) |
| particula_ciano / magenta / amarelo | confettis para um Particle System (UI) ou animação simples |

Botões sugeridos: **Continuar · Repetir nível · Menu principal** (versão ciano).

## Morte (pasta Morte/)
| Ficheiro | Uso |
|---|---|
| fundo_vinheta_vermelha_1920x1080 | escurece os cantos a vermelho |
| emblema_portal_partido_240 | portal partido e apagado |
| titulo_FIM_DE_JOGO | título com efeito glitch (pode tremer 1–2 px na horizontal) |
| subtitulo_VEX_CAIU | subtítulo |

Botões sugeridos: **Recomeçar do checkpoint · Menu principal** (versão vermelha).

## Comum (pasta Comum/)
| Ficheiro | Uso |
|---|---|
| painel_ciano_9slice / painel_vermelho_9slice | painel central |
| botao_{ciano,vermelho}_{normal,selecionado,pressionado} | botões (630×84) |
| separador | linha entre o título e as estatísticas |

## Posições (Canvas 1920×1080, origem no canto superior esquerdo)
| Elemento | Vitória | Morte |
|---|---|---|
| painel central | 390, 195 · 1140 × 570 | 390, 225 · 1140 × 585 |
| emblema | centrado, y = 30 | centrado, y = 60 |
| título | centrado, y = 300 | centrado, y = 345 |
| subtítulo | centrado, y = 420 | centrado, y = 465 |
| botões | centrados, primeiro em y = 789, espaçamento 93 | centrados, primeiro em y = 834, espaçamento 93 |
