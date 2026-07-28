var click = 0;

$(document).on('click', '.plusButton', function () {
    let journey = $(this).closest('.form_content').attr('id');
    let infantvalue = parseInt($(this).closest('.select_people_list').find('div#InfantValue strong').html());
    let childvalue = parseInt($(this).closest('.select_people_list').find('div#ChildValue strong').html());
    let adultvalue = parseInt($(this).closest('.select_people_list').find('div#AdultValue strong').html());
    let totalvalue = childvalue + infantvalue + adultvalue;
    click = parseInt($(this).closest('.select_num_wrapper').find('div#AdultValue strong').html());
    if (click >= 0 && totalvalue<9) {
        click += 1;
        $(this).closest('.select_num_wrapper').find('div#AdultValue strong').html(click);
        $(this).closest('.select_num_wrapper').find('#AdultValueinput').val(click);
        ticketCountshow(journey);
    }
});
$(document).on('click', '.minusButton', function () {
    let journey = $(this).closest('.form_content').attr('id');
    let infantvalue = parseInt($(this).closest('.select_people_list').find('div#InfantValue strong').html());
    let childvalue = parseInt($(this).closest('.select_people_list').find('div#ChildValue strong').html());
    let adultvalue = parseInt($(this).closest('.select_people_list').find('div#AdultValue strong').html());
    click = parseInt(adultvalue);
    if (click > 0 && click <= 9) {
        click -= 1;
        $(this).closest('.select_num_wrapper').find('div#AdultValue strong').html(click);
        $(this).closest('.select_people_list').find('#AdultValueinput').val(click);
        ticketCountshow(journey);
    }
    if (click <=0) {
        $(this).closest('.select_people_list').find('div#AdultValue strong').html(1);
        $(this).closest('.select_people_list').find('#AdultValueinput').val(1);
        ticketCountshow(journey);
    }
});
$(document).on('click', '.plusButtonChild', function () {
    let journey = $(this).closest('.form_content').attr('id');
    let adultvalue = parseInt($(this).closest('.select_people_list').find('div#AdultValue strong').html());
    let infantvalue = parseInt($(this).closest('.select_people_list').find('div#InfantValue strong').html());
    let childvalue = parseInt($(this).closest('.select_people_list').find('div#ChildValue strong').html());
    let value = adultvalue + childvalue + infantvalue;
    click = childvalue;
    let totalvalue = 9 - (adultvalue + infantvalue + click);
    if (click >= 0 && click < value && totalvalue > 0) {
        click += 1;
        $(this).closest('.select_num_wrapper').find('div#ChildValue strong').html(click);
        $(this).closest('.select_num_wrapper').find('#ChildValueinput').val(click);
        ticketCountshow(journey);
    }
});
$(document).on('click', '.minusButtonChild', function () {
    let journey = $(this).closest('.form_content').attr('id');
    click = parseInt($(this).closest('.select_num_wrapper').find('div#ChildValue strong').html());
    if (click > 0 && click <= 9) {
        click -= 1;
        $(this).closest('.select_num_wrapper').find('div#ChildValue strong').html(click);
        $(this).closest('.select_num_wrapper').find('#ChildValueinput').val(click);
        ticketCountshow(journey);
    }
});

$(document).on('click', '.plusButtonInfant', function () {
    let journey = $(this).closest('.form_content').attr('id');
    let adultvalue = parseInt($(this).closest('.select_people_list').find('div#AdultValue strong').html());
    let childvalue = parseInt($(this).closest('.select_people_list').find('div#ChildValue strong').html());
    let infantvalue = parseInt($(this).closest('.select_people_list').find('div#InfantValue strong').html());
    let value = adultvalue + childvalue + infantvalue;
    click = infantvalue;
    let totalvalue = (adultvalue + childvalue + infantvalue);
    if (click >= 0 && click < value && totalvalue <9) {
        click += 1;
        $(this).closest('.select_num_wrapper').find('div#InfantValue strong').html(click);
        $(this).closest('.select_num_wrapper').find('#InfantValueinput').val(click);
        ticketCountshow(journey);

    }
});
$(document).on('click', '.minusButtonInfant', function () {
    let journey = $(this).closest('.form_content').attr('id');
    let adultvalue = parseInt($(this).closest('.select_people_list').find('div#AdultValue strong').html());
    let childvalue = parseInt($(this).closest('.select_people_list').find('div#ChildValue strong').html());
    adultvalue = adultvalue - childvalue;
    click = parseInt($(this).closest('.select_num_wrapper').find('div#InfantValue strong').html());
    if (click > 0 && click <= 9) {
        click -= 1;
        $(this).closest('.select_num_wrapper').find('div#InfantValue strong').html(click);
        $(this).closest('.select_num_wrapper').find('#InfantValueinput').val(click);
        ticketCountshow(journey);
    }
});
function ticketCountshow(journey) {
    let msg = "";
    $(".select_people_show").html(msg);
    let AdultValueinput = $("#" + journey).find("#AdultValueinput").val();
    if (AdultValueinput != 0) {
        msg = AdultValueinput + " Adult ";
    }
    let ChildValueinput = $("#" + journey).find("#ChildValueinput").val();
    if (ChildValueinput != 0) {
        msg = msg + ChildValueinput + " Child ";
    }
    let InfantValueinput = $("#" + journey).find("#InfantValueinput").val();
    if (InfantValueinput != 0) {
        msg = msg + InfantValueinput + " Infant ";
    }
    if (msg != "") {
        $(".select_people_show").html(msg);
        if ($(".select_people").html() != "") {
           
            $(".select_people").find('.heretraveller').html(msg);
        }
    } else {
        if ($(".select_people").html() != "") {
            $(".select_people").find('.heretraveller').html(msg);
        } else {
            $(".select_people_show").html("0 Passanger");
        }
    }
}