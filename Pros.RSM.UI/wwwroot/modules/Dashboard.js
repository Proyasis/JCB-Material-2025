var Dashboard = (function () {
    var profileLossCompareChart = function () {
        var chart = c3.generate({
            data: {
                columns: [
                    ['data1', -30, 200, -100, -400, 150, 250]

                ],
               
                colors: {

                    'data1': function (d) { return d.value < 0 ? '#C00' : '#0C0'; }
                },
                type: 'spline'
            },
            axis: {
                y: {
                    max: 400,
                    min: -400,
                    // Range includes padding, set 0 if no padding needed
                    // padding: {top:0, bottom:0}
                }
            }
        });
    }
    return {
        ProfileLossCompareChart: profileLossCompareChart,

    }
}());