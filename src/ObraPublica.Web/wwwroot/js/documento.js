document.addEventListener('DOMContentLoaded', function () {
    var selectorTipo = document.getElementById('TipoDocumentoId');
    var indicadorRequerido = document.getElementById('indicador-requerido');

    if (!selectorTipo || !indicadorRequerido) return;

    function actualizarIndicador() {
        var tipoId = selectorTipo.value;
        if (!tipoId || !tiposConVencimiento) {
            indicadorRequerido.style.display = 'none';
            return;
        }
        var requiere = tiposConVencimiento[tipoId];
        indicadorRequerido.style.display = requiere ? 'inline' : 'none';
    }

    selectorTipo.addEventListener('change', actualizarIndicador);
    actualizarIndicador();
});
