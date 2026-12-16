document.addEventListener('DOMContentLoaded', () => {
    const setupModal = (modalId, openId, closeId) => {
        const modal = document.getElementById(modalId);
        const openBtn = document.getElementById(openId);
        const closeBtn = document.getElementById(closeId);

        if (openBtn && modal) {
            openBtn.addEventListener('click', () => {
                modal.classList.add('active');
            });
        }
        if (closeBtn && modal) {
            closeBtn.addEventListener('click', () => {
                modal.classList.remove('active');
            });
        }
    };

    setupModal('emergencyModal', 'openModalBtn', 'closeModalBtn');
    setupModal('profileModal', 'openProfileBtn', 'closeProfileBtn');
    setupModal('teamModal', 'openTeamModalBtn', 'closeTeamModalBtn');
    setupModal('editEmergencyModal', null, 'closeEditCitizenModalBtn');

  
    const roleSelect = document.getElementById('role');
    const teamIdGroup = document.getElementById('teamIdGroup');
    const teamIdInput = document.getElementById('teamId');

    if (roleSelect && teamIdGroup && teamIdInput) {
        const updateTeamField = () => {
            const showTeam = roleSelect.value === 'Team';
            teamIdGroup.style.display = showTeam ? 'block' : 'none';
            teamIdInput.required = showTeam;
            if (!showTeam) {
                teamIdInput.value = '';
            }
        };

        roleSelect.addEventListener('change', updateTeamField);
        updateTeamField();
    }

  
    const teamTabs = document.querySelectorAll('.nav-link[data-team-tab]');
    if (teamTabs.length > 0) {
        teamTabs.forEach(tab => {
            tab.addEventListener('click', (e) => {
                e.preventDefault();
                teamTabs.forEach(t => t.classList.remove('active'));
                tab.classList.add('active');

                const isAll = tab.dataset.teamTab === 'all';
                const pageTitleEl = document.getElementById('pageTitle');
                const statsEl = document.getElementById('statsSection');
                const activeEl = document.getElementById('activeSection');
                const allEl = document.getElementById('allSection');

                if (pageTitleEl) pageTitleEl.textContent = isAll ? 'All Emergencies' : 'Team Dashboard';
                if (statsEl) statsEl.style.display = isAll ? 'none' : '';
                if (activeEl) activeEl.style.display = isAll ? 'none' : '';
                if (allEl) allEl.style.display = isAll ? '' : 'none';
            });
        });
    }

    
    const navLinks = document.querySelectorAll('.nav-link[data-tab]');
    const statsSection = document.querySelector('.stats-grid');
    const emergenciesSection = document.getElementById('emergenciesSection');
    const teamsSection = document.getElementById('teamsSection');
    const pageTitle = document.getElementById('pageTitle');
    const addEmergencyBtn = document.getElementById('openModalBtn');
    const addTeamBtn = document.getElementById('openTeamModalBtn');

    if (navLinks.length > 0 && emergenciesSection && teamsSection) {
        const switchTab = (tab) => {
            navLinks.forEach(link => {
                link.classList.toggle('active', link.dataset.tab === tab);
            });

            if (tab === 'dashboard') {
                if (pageTitle) pageTitle.textContent = 'Admin Dashboard';
                if (statsSection) statsSection.style.display = '';
                emergenciesSection.style.display = '';
                teamsSection.style.display = '';
                if (addEmergencyBtn) addEmergencyBtn.style.display = '';
                if (addTeamBtn) addTeamBtn.style.display = 'none';
            } else if (tab === 'emergencies') {
                if (pageTitle) pageTitle.textContent = 'Emergencies';
                if (statsSection) statsSection.style.display = 'none';
                emergenciesSection.style.display = '';
                teamsSection.style.display = 'none';
                if (addEmergencyBtn) addEmergencyBtn.style.display = '';
                if (addTeamBtn) addTeamBtn.style.display = 'none';
            } else if (tab === 'teams') {
                if (pageTitle) pageTitle.textContent = 'Teams';
                if (statsSection) statsSection.style.display = 'none';
                emergenciesSection.style.display = 'none';
                teamsSection.style.display = '';
                if (addEmergencyBtn) addEmergencyBtn.style.display = 'none';
                if (addTeamBtn) addTeamBtn.style.display = '';
            }
        };

        navLinks.forEach(link => {
            link.addEventListener('click', (e) => {
                e.preventDefault();
                switchTab(link.dataset.tab);
            });
        });
    }

  
    const mapContainer = document.getElementById('reportMap');
    const openEmergencyBtn = document.getElementById('openModalBtn');
    const detectBtn = document.getElementById('detectLocationBtn');
    const latInput = document.getElementById('latInput');
    const lngInput = document.getElementById('lngInput');
    const locationInput = document.getElementById('location');

    let mapInstance = null;
    let markerInstance = null;

    const fetchAddressName = async (lat, lng) => {
        if (!locationInput) return;
        locationInput.placeholder = 'Fetching address...';
        try {
            const url = 'https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat=' + lat + '&lon=' + lng + '&accept-language=ar,en';
            const res = await fetch(url);
            if (!res.ok) throw new Error('Geocoding failed');
            const data = await res.json();

            if (data && data.display_name) {
                const shortAddress = data.display_name
                    .split(',')
                    .slice(0, 3)
                    .map(s => s.trim())
                    .filter(Boolean)
                    .join(', ');
                locationInput.value = shortAddress;
            }
        } catch (err) {
            if (!locationInput.value.trim()) {
                locationInput.value = lat.toFixed(5) + ', ' + lng.toFixed(5);
            }
        } finally {
            locationInput.placeholder = 'Type address or pick/detect on map';
        }
    };

    const setCoordinates = (lat, lng, shouldLookupAddress = false) => {
        if (latInput) latInput.value = lat.toFixed(6);
        if (lngInput) lngInput.value = lng.toFixed(6);
        if (markerInstance) markerInstance.setLatLng([lat, lng]);
        if (mapInstance) mapInstance.setView([lat, lng], 15);
        if (shouldLookupAddress) {
            fetchAddressName(lat, lng);
        }
    };

    const initReportMap = () => {
        if (!mapContainer || typeof L === 'undefined') return;

        try {
            if (!mapInstance) {
                mapInstance = L.map('reportMap').setView([30.0444, 31.2357], 13);
                L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
                    attribution: '© OpenStreetMap'
                }).addTo(mapInstance);

                markerInstance = L.marker([30.0444, 31.2357], { draggable: true }).addTo(mapInstance);

                mapInstance.on('click', (e) => {
                    setCoordinates(e.latlng.lat, e.latlng.lng, true);
                });

                markerInstance.on('dragend', () => {
                    const pos = markerInstance.getLatLng();
                    setCoordinates(pos.lat, pos.lng, true);
                });
            }

            setTimeout(() => {
                if (mapInstance) mapInstance.invalidateSize();
            }, 150);
        } catch (e) {
            console.error('Map init error:', e);
        }
    };

    if (openEmergencyBtn) {
        openEmergencyBtn.addEventListener('click', initReportMap);
    }

    if (detectBtn && navigator.geolocation) {
        detectBtn.addEventListener('click', () => {
            initReportMap();
            const originalText = detectBtn.textContent;
            detectBtn.textContent = 'Locating...';
            detectBtn.disabled = true;

            navigator.geolocation.getCurrentPosition(
                (pos) => {
                    setCoordinates(pos.coords.latitude, pos.coords.longitude, true);
                    detectBtn.textContent = '📍 Location Set';
                    detectBtn.disabled = false;
                    setTimeout(() => {
                        detectBtn.textContent = originalText;
                    }, 2000);
                },
                (err) => {
                    let msg = 'تعذر تحديد موقعك تلقائياً. اضغط على مكانك على الخريطة أو اكتب العنوان.';
                    if (err.code === err.PERMISSION_DENIED) {
                        msg = 'تم رفض إذن الموقع من المتصفح. اسمح بالوصول للموقع أو حدده على الخريطة.';
                    }
                    alert(msg);
                    detectBtn.textContent = originalText;
                    detectBtn.disabled = false;
                },
                { enableHighAccuracy: true, timeout: 10000, maximumAge: 0 }
            );
        });
    }
});

function openAssignModal(id) {
    const el = document.getElementById('assignEmergencyId');
    const modal = document.getElementById('assignModal');
    if (el) el.value = id;
    if (modal) modal.classList.add('active');
}

function openEditModalFromBtn(btn) {
    document.getElementById('editId').value = btn.dataset.id || '';
    document.getElementById('editDesc').value = btn.dataset.desc || '';
    document.getElementById('editLocation').value = btn.dataset.location || '';
    document.getElementById('editType').value = btn.dataset.type || 'Medical';
    document.getElementById('editLevel').value = btn.dataset.level || 'Medium';
    document.getElementById('editModal').classList.add('active');
}

function openCitizenEditModal(btn) {
    document.getElementById('editCitizenEmergId').value = btn.dataset.id || '';
    document.getElementById('editCitizenDesc').value = btn.dataset.desc || '';
    document.getElementById('editCitizenLocation').value = btn.dataset.location || '';
    document.getElementById('editCitizenType').value = btn.dataset.type || 'Medical';
    document.getElementById('editCitizenLevel').value = btn.dataset.level || 'Medium';
    document.getElementById('editCitizenLat').value = btn.dataset.lat || '';
    document.getElementById('editCitizenLng').value = btn.dataset.lng || '';
    document.getElementById('editEmergencyModal').classList.add('active');
}

let originalAdviceText = '';
let translatedAdviceText = '';
let isAdviceArabic = false;

window.openAdviceModal = function (btn) {
    originalAdviceText = btn.getAttribute('data-advice') || '';
    translatedAdviceText = '';
    isAdviceArabic = false;

    const modal = document.getElementById('adviceModal');
    const contentEl = document.getElementById('adviceContent');
    const translateBtn = document.getElementById('translateAdviceBtn');

    if (contentEl) {
        contentEl.textContent = originalAdviceText;
        contentEl.style.direction = 'ltr';
        contentEl.style.textAlign = 'left';
    }
    if (translateBtn) {
        translateBtn.textContent = 'ترجمة للعربية';
        translateBtn.disabled = false;
    }
    if (modal) {
        modal.style.display = 'flex';
        modal.classList.add('active');
    }
};

window.closeAdviceModal = function () {
    const modal = document.getElementById('adviceModal');
    if (modal) {
        modal.style.display = 'none';
        modal.classList.remove('active');
    }
};

window.toggleAdviceTranslation = async function () {
    const contentEl = document.getElementById('adviceContent');
    const translateBtn = document.getElementById('translateAdviceBtn');
    if (!contentEl || !translateBtn) return;

    if (isAdviceArabic) {
        contentEl.textContent = originalAdviceText;
        contentEl.style.direction = 'ltr';
        contentEl.style.textAlign = 'left';
        translateBtn.textContent = 'ترجمة للعربية';
        isAdviceArabic = false;
        return;
    }

    if (translatedAdviceText) {
        contentEl.textContent = translatedAdviceText;
        contentEl.style.direction = 'rtl';
        contentEl.style.textAlign = 'right';
        translateBtn.textContent = 'Show English';
        isAdviceArabic = true;
        return;
    }

    translateBtn.textContent = 'جاري الترجمة...';
    translateBtn.disabled = true;

    try {
        const res = await fetch('/Citizen/TranslateAdvice', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(originalAdviceText)
        });

        if (!res.ok) throw new Error('Failed');
        const data = await res.json();

        translatedAdviceText = data.translated;
        contentEl.textContent = translatedAdviceText;
        contentEl.style.direction = 'rtl';
        contentEl.style.textAlign = 'right';
        translateBtn.textContent = 'Show English';
        isAdviceArabic = true;
    } catch {
        alert('تعذر الترجمة حالياً، حاول مرة أخرى.');
        translateBtn.textContent = 'ترجمة للعربية';
    } finally {
        translateBtn.disabled = false;
    }
};