$(document).ready(function () {
    var dp = $('#<%=DateofBirth.ClientID%>');
    dp.datepicker({
        changeMonth: true,
        changeYear: true,
        format: "MM dd, yyyy",
        language: "tr"
    }).on('changeDate', function (ev) {
        $(this).blur();
        $(this).datepicker('hide');
    });
});