function init() {
    // Your location (latitude, longitude)
    var myLatlng = new google.maps.LatLng(40.69847032728747, -73.9514422416687);

    var mapOptions = {
        zoom: 14,               // 7 was too far out; 14 shows street level
        center: myLatlng,
        scrollwheel: false,
        styles: [
            {
                "featureType": "administrative.country",
                "elementType": "geometry",
                "stylers": [
                    { "visibility": "simplified" },
                    { "hue": "#ff0000" }
                ]
            }
        ]
    };

    var mapElement = document.getElementById('map');
    if (!mapElement) return;

    var map = new google.maps.Map(mapElement, mapOptions);

    // Marker placed directly, no geocoding request needed
    new google.maps.Marker({
        position: myLatlng,
        map: map,
        icon: 'images/loc.png'   // remove this line if the icon is missing
    });
}

window.addEventListener('load', init);