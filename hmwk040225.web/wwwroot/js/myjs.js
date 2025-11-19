$(() => {

    let personNum = 0;

    $("#add-rows").on('click', function () {

        personNum++;

        $('#ppl-rows').append(`<div class="row person-row" style="margin-bottom: 10px;">
            <div class="col-md-4">
                <input class="form-control" type="text" name="people[${personNum}].FirstName" placeholder="First Name" />
            </div>
            <div class="col-md-4">
                <input class="form-control" type="text" name="people[${personNum}].LastName" placeholder="Last Name" />
            </div>
            <div class="col-md-4">
                <input class="form-control" type="text" name="people[${personNum}].Age" placeholder="Age" />
            </div>
        </div>`);
    });
});
