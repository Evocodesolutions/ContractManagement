const localLevelFId = 498;
var mapCenter = new Array();
var coordinatesDataForMap = new Array();
var geoJasonData = new Array();
function loadJSONFile(callback) {
    var xmlobj = new XMLHttpRequest();
    xmlobj.overrideMimeType("application/json");
    xmlobj.open('GET', window.location.origin + '/Scripts/nepal-municipalities.json', true); // Provide complete path to your json file here. Change true to false for synchronous loading.
    xmlobj.onreadystatechange = function () {
        if (xmlobj.readyState == 4 && xmlobj.status == "200") {
            // Required use of an anonymous callback as .open will NOT return a value but simply returns undefined in asynchronous mode
            callback(xmlobj.responseText);
        }
    };
    xmlobj.send(null);
}
$(function () {
    loadJSONFile(function (response) {
        var jsonDataOfMap = JSON.parse(response);
        jsonDataOfMap.features
            .map((jsonData) => {
                if (jsonData.properties.F_ID === localLevelFId) {
                    var allCoordinates = jsonData.geometry.coordinates[0];
                    mapCenter[0] = allCoordinates[0];
                    coordinatesDataForMap = allCoordinates.map((data, i) => {
                        var latlng = [data[1], data[0]];
                        if (i === 0) mapCenter = latlng;
                        return latlng;
                    });
                }
            })

        var page = $('#mapOfLeaflet').html();
        if (page === "yojana") {
            mapFunctionLoad()
        } else {
            $.get(window.location.origin + '/Admin/Yojana/GetYojanListForGisMap', function (data) {
                YojanaMapLoad(data)
            });
        }
    });
});
function mapFunctionLoad() {
    var map = L.map("mapOfLeaflet", {
        center: mapCenter,
        zoom: 10,
    });

    L.tileLayer("https://tile.openstreetmap.org/{z}/{x}/{y}.png?{foo}", {
        foo: "bar",
        attribution:
            '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors',
    }).addTo(map);

    var latitude = $('#Latitude').val();
    var longitude = $('#Longitude').val();
    if (latitude && longitude) {
        L.marker([latitude, longitude]).addTo(map);
    }
    var marker;
    map.on('click', function (e) {
        var coord = e.latlng;
        if (marker || (latitude && longitude)) { // check
            map.eachLayer((layer) => {
                if (layer instanceof L.Marker) {
                    layer.remove();
                }
            });
        }
        marker = [coord.lat, coord.lng]
        L.marker(marker).addTo(map);
        $('#Latitude').val(coord.lat);
        $('#Longitude').val(coord.lng);
        alert("Update location on " + coord.lat + ", " + coord.lng)
    });

}

function YojanaMapLoad(data) {    
    var map = L.map("mapOfLeaflet", {
        center: mapCenter,
        zoom: 10,
    });

    L.tileLayer("https://tile.openstreetmap.org/{z}/{x}/{y}.png?{foo}", {
        foo: "bar",
        attribution:
            '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors',
    }).addTo(map);

    populateOffice(data, map);

    var officeLayer = L.geoJSON(makeGeoJsonData(data), {
        onEachFeature: showPopup,
        pointToLayer: function (feature, latlng) {
            return L.marker(latlng);
        },
    }).addTo(map);    
}

function populateOffice(data, map) {
    const ul = document.querySelector('.list');
    data.forEach((item) => {
        const li = document.createElement('li');
        const div = document.createElement('div');
        const a = document.createElement('a');
        const p = document.createElement('p');
        a.addEventListener('click', () => {
            const lat = item.Latitude;
            const lng = item.Longitude;
            map.flyTo([lat, lng], 14, {
                duration: 3
            });
            setTimeout(() => {
                L.popup({ closeButton: false, offset: L.point(0, -2) })
                    .setLatLng([lat, lng])
                    .setContent(makePopupcontent(item))
                    .openOn(map);
            }, 3000)
        });
        div.classList.add('yojana-item');
        a.innerText = item.YojanaNameNepali + " (" + item.YojanaCode + ")";
        a.href = "#";
        p.innerText = "रकम : " + item.EstimatedAmt;
        div.appendChild(a);
        div.appendChild(p);
        li.appendChild(div);
        ul.appendChild(li);
    });
}
function makePopupcontent(yojana) {    
    return `
    <div>
      <h5>${yojana.properties.name}</h5>
      <p>रकम : ${yojana.properties.amount}</p>
    </div>
  `;
}
function showPopup(feature, layer) {
    layer.bindPopup(makePopupcontent(feature));
}
function showPopup(feature, layer) {
    layer.bindPopup(makePopupcontent(feature), { closeButton: false, offset: L.point(0, -2) });
}
function makeGeoJsonData(data) {
    return data.map((yojana) => {
        return {
            "type": "Feature",
            "geometry": {
                "type": "Point",
                "coordinates": [yojana.Longitude, yojana.Latitude]
            },
            "properties": {
                "name": yojana.YojanaNameNepali,
                "amount": yojana.EstimatedAmt
            }
        }
    })
}