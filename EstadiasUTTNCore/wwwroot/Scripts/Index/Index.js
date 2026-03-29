$(".btnDetails").click(function (exe) {
    $("#modal-content").load("/IndexVmodels/Details/" + (this).data("id"));
});