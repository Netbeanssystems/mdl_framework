var RandomNumber = 0;
$.fn.quickValidate = function()
{
    var $form = this,
        $inputs = $form.find('input:text, input:password'),
    $submit = $form.find('input:button');
    var filters = {
        firstname: {
            regex: /^[A-Za-z]{2,}$/,
            error: 'must only contain letters and must be at lest 2 characters long'
        },
        lastname: {
            regex: /^[A-Za-z]{2,}$/,
            error: 'must only contain letters and must be at lest 2 characters long'
        },
        fullname: {
            regex: /^[A-Za-z]{4,}$/,
            error: 'Must be at least 4 characters long, and must only contain letters.'
        },
        pass: {
            regex: /(?=.*\d).{6,}/,
            error: 'Must be at least 6 characters long and contain at least one number.'
        },

        Repass: {
            regex: /(?=.*\d)(?=.*[a-z])(?=.*[A-Z]).{6,}/,
            error: 'the two password doesnot match'
        },
        email: {
            regex: /^[\w\-\.\+]+\@[a-zA-Z0-9\.\-]+\.[a-zA-z0-9]{2,4}$/,
            error: 'Must be a valid e-mail address (user@gmail.com)'
        },
        phone: {
            regex: /^[2-9]\d{2}-\d{3}-\d{4}$/,
            error: 'Must be a valid US phone number (999-999-9999)'
        }
    };
    var validate = function(klass, value)
    {
        var isValid = true,
            error = '';
        if (!value && /required/.test(klass)) {
            error = 'This field is required';
            isValid = false;
        } else {
            klass = klass.split(/\s/);
            $.each(klass, function(i, k)
            {
                if (filters[k]) {
                    if (value && !filters[k].regex.test(value)) {
                        isValid = false;
                        error = filters[k].error;
                    }
                }
            });
        }
        return {
            isValid: isValid,
            error: error
        }
    };
    var printError = function($input)
    {
        var klass = $input.attr('class'),
                value = $input.val(),
                test = validate(klass, value),
                $error = $('<span class="error">' + test.error + '</span>'),
                $icon = $('<i class="error-icon"></i>');
        $input.removeClass('invalid').siblings('.error, .error-icon').remove();
        if ($input.attr('class') == 'required Repass') {

            if ($('.Repass').val() == $('.pass').val() && $('.Repass').val().length > 0) {
                $input.removeClass('invalid').siblings('.error, .error-icon').remove();
            }
            else {
                $input.addClass('invalid');
                $error.add($icon).insertAfter($input);
                $icon.hover(function()
                {
                    $(this).siblings('.error').toggle();
                });
            }
        }
        else {

            if (!test.isValid) {
                $input.addClass('invalid');
                $error.add($icon).insertAfter($input);
                $icon.hover(function()
                {
                    $(this).siblings('.error').toggle();
                });

            }
        }
    };
    $inputs.each(function()
    {
        if ($(this).is('.required')) {
            printError($(this));
        }
    });
    $inputs.keyup(function()
    {
        printError($(this));
        $(this).next().hover();

    });
    $submit.click(function(e)
    {
        if ($form.find('input.invalid').length) {
            e.preventDefault();
            alert('The form does not validate! Check again...');
        }
        else {
            if (RandomNumber == $('#txtSum').val().trim()) {
                alert('The sum is correct');
            }
            else {
                alert('all Form are good');
            }
        }
    });

    return this;
};
function sum()
{
    var Randomnumber1 = Math.floor(Math.random() * 10);
    var Randomnumber2 = Math.floor(Math.random() * 10);

    $('#Sum').text(' ' + Randomnumber1 + '+' + Randomnumber2);
    RandomNumber = Randomnumber1 + Randomnumber2;
}
sum();

var alpha = /[ A-Za-z]/;
var numeric = /[0-9]/;
var customcharacters = /[ A-Za-z0-9]/;

//Ankit
function validateKeypressAlpha() {
    var keyChar = String.fromCharCode(event.which || event.keyCode);
    if (/[A-Za-z ]/i.test(keyChar) === false) event.preventDefault();
}

function validateKeypressCustom() {
    var keyChar = String.fromCharCode(event.which || event.keyCode);
    if (/[A-Za-z0-9$#&@. ]/i.test(keyChar) === false) event.preventDefault();
}

function validateKeypressAllSymbol() {
    var keyChar = String.fromCharCode(event.which || event.keyCode);
    if (/[A-Za-z0-9 ]/i.test(keyChar) === false) event.preventDefault();
}

function validateKeypressAllTime() {
    var keyChar = String.fromCharCode(event.which || event.keyCode);
    if (/[0-9:]/i.test(keyChar) === false) event.preventDefault();
}

function validateKeypressAllNumber() {
    var keyChar = String.fromCharCode(event.which || event.keyCode);
    if (/[0-9]/i.test(keyChar) === false) event.preventDefault();
}
function validateKeypressBlank() {
    var keyChar = String.fromCharCode(event.which || event.keyCode);
    if (/[]/i.test(keyChar) === false) event.preventDefault();
}

function validateKeypressemail() {
    var keyChar = String.fromCharCode(event.which || event.keyCode);
    if (/[A-Za-z0-9.@]/i.test(keyChar) === false) event.preventDefault();
}
function validateKeypressaddress() {
    var keyChar = String.fromCharCode(event.which || event.keyCode);
    if (/[A-Za-z0-9,/\-:. /()]/i.test(keyChar) === false) event.preventDefault();
}
function regex(evt, regexPattern, errorMsg) {
    debugger;
    var charCode = (evt.which) ? evt.which : evt.keyCode;
    var charStr = String.fromCharCode(charCode);

    // Create a regex object from the passed pattern
    var regex = new RegExp(regexPattern);
    var inputField = evt.target;
    var inputFieldId = inputField.id;

    // Check if the charStr matches the regex pattern
    if (regex.test(charStr)) {
        if (errorMsg != undefined) validationshow(inputFieldId, errorMsg);
        return true;
    } else {
        if (errorMsg != undefined) validationshow(inputFieldId, errorMsg);
        return false;
    }
}

function validationshow(id, msg) {
    debugger;
    const inputField = document.getElementById(id);

    // Remove any existing error message
    const existingError = inputField.nextElementSibling;
    if (existingError && existingError.classList.contains('error-message')) {
        existingError.remove();
    }
    if (id.toLowerCase().includes("mob")) {
        if (inputField.value.length !== 10) {
            const errorMessage = document.createElement('span');
            errorMessage.textContent = msg;
            errorMessage.className = 'error-message'; // Add a class for styling if needed
            errorMessage.style.color = 'red'; // Optional styling

            // Insert the error message after the input field
            inputField.parentNode.insertBefore(errorMessage, inputField.nextSibling);

            inputField.focus();
            //return false;
        }
    } else if (id.toLowerCase().includes("email")) {
        var emailRegex = /^\w+([\.-]?\w+)*@\w+[A-Za-z\.-]*(\.\w{2,3})*(\.\w{2,3})+$/;;

        if (!emailRegex.test(inputField.value)) {
            const errorMessage = document.createElement('span');
            errorMessage.textContent = msg;
            errorMessage.className = 'error-message'; // Add a class for styling if needed
            errorMessage.style.color = 'red'; // Optional styling

            // Insert the error message after the input field
            inputField.parentNode.insertBefore(errorMessage, inputField.nextSibling);

            inputField.focus();
            //return false;
        }
    } else if (id.toLowerCase().includes("pan")) {
        var emailRegex = /[A-Z]{5}[0-9]{4}[A-Z]{1}/;

        if (!emailRegex.test(inputField.value)) {
            const errorMessage = document.createElement('span');
            errorMessage.textContent = msg;
            errorMessage.className = 'error-message'; // Add a class for styling if needed
            errorMessage.style.color = 'red'; // Optional styling

            // Insert the error message after the input field
            inputField.parentNode.insertBefore(errorMessage, inputField.nextSibling);

            inputField.focus();
            //return false;
        }
    }

    //return true; // Return true if validation passes
}