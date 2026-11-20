// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
// Impede o duplo envio: nos formulários 
$(document).on('submit', 'form[data-prevent-double-submit]', function (event) {
    if (event.isDefaultPrevented()) return;

    $(this).find('button[type="submit"]').each(function () {
        $(this).data('original-text', $(this).text())
            .prop('disabled', true)
            .text('Enviando...');
    });
});

// O botão "Voltar" do navegador pode restaurar a página com o botão ainda desabilitado.
$(window).on('pageshow', function (event) {
    if(!event.originalEvent.persisted) return;
    
    $('form[data-prevent-double-submit] button[type="submit"]:disabled').each(function() {
        $(this).prop('disabled', false).text($(this).data('original-text'));
    });
})